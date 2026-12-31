import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Booking } from '../../models/booking.models';
import { BookingService } from '../../services/booking.service';
import { extractApiError } from '../../services/error-utils';

@Component({
  selector: 'app-my-bookings',
  imports: [RouterLink, FormsModule, CurrencyPipe, DatePipe],
  templateUrl: './my-bookings.html',
  styleUrl: './my-bookings.css',
})
export class MyBookingsComponent implements OnInit {
  private readonly bookingService = inject(BookingService);

  protected readonly bookings = signal<Booking[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly successMessage = signal<string | null>(null);

  protected readonly cancelTarget = signal<Booking | null>(null);
  protected readonly cancelReason = signal('');
  protected readonly isCancelling = signal(false);
  protected readonly cancelError = signal<string | null>(null);

  ngOnInit(): void {
    this.loadBookings();
  }

  protected loadBookings(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.bookingService.getMyBookings().subscribe({
      next: (data) => {
        this.bookings.set(data);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.errorMessage.set(extractApiError(err, 'Unable to load your bookings.'));
        this.isLoading.set(false);
      },
    });
  }

  protected canCancel(booking: Booking): boolean {
    return (
      booking.status === 'Confirmed' &&
      new Date(booking.trip.departureTime).getTime() > Date.now()
    );
  }

  protected openCancelModal(booking: Booking): void {
    this.cancelTarget.set(booking);
    this.cancelReason.set('');
    this.cancelError.set(null);
  }

  protected closeCancelModal(): void {
    if (!this.isCancelling()) {
      this.cancelTarget.set(null);
      this.cancelReason.set('');
      this.cancelError.set(null);
    }
  }

  protected confirmCancel(): void {
    const target = this.cancelTarget();
    if (!target) {
      return;
    }

    this.isCancelling.set(true);
    this.cancelError.set(null);

    const trimmedReason = this.cancelReason().trim();
    this.bookingService
      .cancelBooking(target.id, { reason: trimmedReason || undefined })
      .subscribe({
        next: (updated) => {
          this.bookings.update((list) =>
            list.map((item) => (item.id === updated.id ? updated : item))
          );
          this.successMessage.set(`Booking ${updated.bookingReference.slice(0, 8)} has been cancelled.`);
          this.isCancelling.set(false);
          this.cancelTarget.set(null);
        },
        error: (err) => {
          this.cancelError.set(extractApiError(err, 'Unable to cancel booking.'));
          this.isCancelling.set(false);
        },
      });
  }
}
