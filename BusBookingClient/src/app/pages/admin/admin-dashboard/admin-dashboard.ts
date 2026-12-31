import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { Bus } from '../../../models/bus.models';
import { TripSummary } from '../../../models/trip.models';
import { AuthService } from '../../../services/auth.service';
import { BusService } from '../../../services/bus.service';
import { extractApiError } from '../../../services/error-utils';
import { TripService } from '../../../services/trip.service';

@Component({
  selector: 'app-admin-dashboard',
  imports: [RouterLink, CurrencyPipe, DatePipe],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css',
})
export class AdminDashboardComponent implements OnInit {
  private readonly busService = inject(BusService);
  private readonly tripService = inject(TripService);
  protected readonly authService = inject(AuthService);

  protected readonly buses = signal<Bus[]>([]);
  protected readonly trips = signal<TripSummary[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal<string | null>(null);

  protected readonly totalSeatCapacity = computed(() =>
    this.buses().reduce((sum, bus) => sum + bus.seatCapacity, 0)
  );

  protected readonly scheduledTripsCount = computed(
    () => this.trips().filter((trip) => (trip.status ?? 'Scheduled') === 'Scheduled').length
  );

  protected readonly openSeatsUpcoming = computed(() =>
    this.trips()
      .filter((trip) => (trip.status ?? 'Scheduled') === 'Scheduled' && new Date(trip.departureTime).getTime() > Date.now())
      .reduce((sum, trip) => sum + trip.availableSeats, 0)
  );

  protected readonly recentTrips = computed(() => this.trips().slice(0, 6));

  ngOnInit(): void {
    this.loadOverview();
  }

  protected loadOverview(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      buses: this.busService.getBuses(),
      trips: this.tripService.getTrips(true),
    }).subscribe({
      next: ({ buses, trips }) => {
        this.buses.set(buses);
        this.trips.set(trips);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.errorMessage.set(extractApiError(err, 'Unable to load admin overview.'));
        this.isLoading.set(false);
      },
    });
  }
}
