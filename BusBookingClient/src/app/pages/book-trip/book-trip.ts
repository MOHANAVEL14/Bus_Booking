import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { Booking } from '../../models/booking.models';
import { TripDetails, TripSeat } from '../../models/trip.models';
import { BookingService } from '../../services/booking.service';
import { extractApiError } from '../../services/error-utils';
import { TripService } from '../../services/trip.service';
import { formatDuration } from '../../utils/trip-format';

@Component({
  selector: 'app-book-trip',
  imports: [RouterLink, CurrencyPipe, DatePipe],
  templateUrl: './book-trip.html',
  styleUrl: './book-trip.css',
})
export class BookTripComponent implements OnInit {
  private readonly tripService = inject(TripService);
  private readonly bookingService = inject(BookingService);

  readonly tripId = input.required<string>();

  protected readonly trip = signal<TripDetails | null>(null);
  protected readonly seats = signal<TripSeat[]>([]);
  protected readonly selectedSeatIds = signal<number[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly isSubmitting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly confirmedBooking = signal<Booking | null>(null);

  protected readonly selectedSeats = computed(() => {
    const selected = new Set(this.selectedSeatIds());
    return this.seats().filter((seat) => selected.has(seat.id));
  });

  protected readonly seatRows = computed(() => {
    const allSeats = this.seats();
    const rows: { left: TripSeat[]; right: TripSeat[] }[] = [];
    for (let i = 0; i < allSeats.length; i += 4) {
      rows.push({
        left: allSeats.slice(i, i + 2),
        right: allSeats.slice(i + 2, i + 4),
      });
    }
    return rows;
  });

  protected readonly availableSeatCount = computed(
    () => this.seats().filter((seat) => seat.isAvailable).length
  );

  protected readonly totalFare = computed(() => {
    const trip = this.trip();
    return trip ? trip.fare * this.selectedSeatIds().length : 0;
  });

  protected readonly isBookable = computed(() => {
    const trip = this.trip();
    if (!trip) {
      return false;
    }
    return trip.status === 'Scheduled' && new Date(trip.departureTime).getTime() > Date.now();
  });

  ngOnInit(): void {
    this.loadTripData();
  }

  protected loadTripData(): void {
    const id = Number(this.tripId());
    if (!Number.isInteger(id) || id <= 0) {
      this.errorMessage.set('Invalid trip ID.');
      this.isLoading.set(false);
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      trip: this.tripService.getTrip(id),
      seats: this.tripService.getTripSeats(id),
    }).subscribe({
      next: ({ trip, seats }) => {
        this.trip.set(trip);
        this.seats.set(seats);
        this.selectedSeatIds.set([]);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.errorMessage.set(extractApiError(err, 'Unable to load trip details.'));
        this.isLoading.set(false);
      },
    });
  }

  protected toggleSeat(seat: TripSeat): void {
    if (!seat.isAvailable || !this.isBookable() || this.isSubmitting()) {
      return;
    }

    const current = this.selectedSeatIds();
    if (current.includes(seat.id)) {
      this.selectedSeatIds.set(current.filter((id) => id !== seat.id));
    } else {
      this.selectedSeatIds.set([...current, seat.id]);
    }
  }

  protected isSelected(seatId: number): boolean {
    return this.selectedSeatIds().includes(seatId);
  }

  protected confirmBooking(): void {
    const trip = this.trip();
    const seatIds = this.selectedSeatIds();

    if (!trip || seatIds.length === 0 || !this.isBookable()) {
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    this.bookingService
      .createBooking({
        busTripId: trip.tripId,
        tripSeatIds: seatIds,
      })
      .subscribe({
        next: (booking) => {
          this.confirmedBooking.set(booking);
          this.isSubmitting.set(false);
        },
        error: (err) => {
          this.errorMessage.set(extractApiError(err, 'Could not confirm booking. Please refresh and try again.'));
          this.isSubmitting.set(false);
          this.loadTripData();
        },
      });
  }

  protected getDuration(departure: string, arrival: string): string {
    return formatDuration(departure, arrival);
  }
}
