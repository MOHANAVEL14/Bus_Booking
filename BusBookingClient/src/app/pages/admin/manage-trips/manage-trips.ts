import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { Bus } from '../../../models/bus.models';
import { TripSummary, TripWriteRequest } from '../../../models/trip.models';
import { BusService } from '../../../services/bus.service';
import { extractApiError } from '../../../services/error-utils';
import { TripService } from '../../../services/trip.service';
import { toDateTimeLocalValue } from '../../../utils/trip-format';

@Component({
  selector: 'app-manage-trips',
  imports: [ReactiveFormsModule, RouterLink, CurrencyPipe, DatePipe],
  templateUrl: './manage-trips.html',
  styleUrl: './manage-trips.css',
})
export class ManageTripsComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly tripService = inject(TripService);
  private readonly busService = inject(BusService);

  protected readonly trips = signal<TripSummary[]>([]);
  protected readonly buses = signal<Bus[]>([]);
  protected readonly statusFilter = signal<'All' | 'Scheduled' | 'Completed' | 'Cancelled'>('All');
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly successMessage = signal<string | null>(null);

  protected readonly showFormModal = signal(false);
  protected readonly editingTrip = signal<TripSummary | null>(null);
  protected readonly isSaving = signal(false);
  protected readonly formError = signal<string | null>(null);

  protected readonly filteredTrips = computed(() => {
    const filter = this.statusFilter();
    if (filter === 'All') {
      return this.trips();
    }
    return this.trips().filter((trip) => (trip.status ?? 'Scheduled') === filter);
  });

  protected readonly tripForm = this.fb.nonNullable.group({
    busId: [0, [Validators.required, Validators.min(1)]],
    source: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
    destination: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
    departureTime: ['', [Validators.required]],
    arrivalTime: ['', [Validators.required]],
    fare: [500, [Validators.required, Validators.min(0.01), Validators.max(1000000)]],
    status: ['Scheduled' as 'Scheduled' | 'Cancelled' | 'Completed', [Validators.required]],
  });

  ngOnInit(): void {
    this.loadData();
  }

  protected loadData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      trips: this.tripService.getTrips(true),
      buses: this.busService.getBuses(),
    }).subscribe({
      next: ({ trips, buses }) => {
        this.trips.set(trips);
        this.buses.set(buses);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.errorMessage.set(extractApiError(err, 'Unable to load trips.'));
        this.isLoading.set(false);
      },
    });
  }

  protected openAddModal(): void {
    this.editingTrip.set(null);
    this.formError.set(null);
    this.tripForm.controls.busId.enable();

    const defaultDeparture = new Date(Date.now() + 24 * 60 * 60 * 1000);
    defaultDeparture.setMinutes(0, 0, 0);
    const defaultArrival = new Date(defaultDeparture.getTime() + 4 * 60 * 60 * 1000);

    this.tripForm.reset({
      busId: this.buses()[0]?.id ?? 0,
      source: '',
      destination: '',
      departureTime: toDateTimeLocalValue(defaultDeparture.toISOString()),
      arrivalTime: toDateTimeLocalValue(defaultArrival.toISOString()),
      fare: 500,
      status: 'Scheduled',
    });
    this.showFormModal.set(true);
  }

  protected openEditModal(trip: TripSummary): void {
    this.editingTrip.set(trip);
    this.formError.set(null);

    this.tripForm.reset({
      busId: trip.busId,
      source: trip.source,
      destination: trip.destination,
      departureTime: toDateTimeLocalValue(trip.departureTime),
      arrivalTime: toDateTimeLocalValue(trip.arrivalTime),
      fare: trip.fare,
      status: (trip.status as 'Scheduled' | 'Cancelled' | 'Completed') ?? 'Scheduled',
    });
    this.tripForm.controls.busId.disable();
    this.showFormModal.set(true);
  }

  protected closeFormModal(): void {
    if (!this.isSaving()) {
      this.showFormModal.set(false);
      this.formError.set(null);
      this.tripForm.controls.busId.enable();
    }
  }

  protected saveTrip(): void {
    if (this.tripForm.invalid) {
      this.tripForm.markAllAsTouched();
      return;
    }

    const raw = this.tripForm.getRawValue();
    const depDate = new Date(raw.departureTime);
    const arrDate = new Date(raw.arrivalTime);

    if (Number.isNaN(depDate.getTime()) || Number.isNaN(arrDate.getTime())) {
      this.formError.set('Please select valid departure and arrival times.');
      return;
    }

    const payload: TripWriteRequest = {
      busId: Number(raw.busId),
      source: raw.source.trim(),
      destination: raw.destination.trim(),
      departureTime: depDate.toISOString(),
      arrivalTime: arrDate.toISOString(),
      fare: Number(raw.fare),
      status: raw.status,
    };

    this.isSaving.set(true);
    this.formError.set(null);

    const editing = this.editingTrip();
    const request$ = editing
      ? this.tripService.updateTrip(editing.tripId, payload)
      : this.tripService.createTrip(payload);

    request$.subscribe({
      next: () => {
        this.isSaving.set(false);
        this.showFormModal.set(false);
        this.tripForm.controls.busId.enable();
        this.successMessage.set(editing ? 'Trip updated successfully.' : 'Trip scheduled successfully.');
        this.loadData();
      },
      error: (err) => {
        this.isSaving.set(false);
        this.formError.set(extractApiError(err, 'Unable to save trip.'));
      },
    });
  }
}
