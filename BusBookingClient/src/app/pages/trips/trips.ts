import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { TripSummary } from '../../models/trip.models';
import { AuthService } from '../../services/auth.service';
import { extractApiError } from '../../services/error-utils';
import { TripService } from '../../services/trip.service';
import { formatDuration, getTodayDateInputValue } from '../../utils/trip-format';

@Component({
  selector: 'app-trips',
  imports: [ReactiveFormsModule, RouterLink, CurrencyPipe, DatePipe],
  templateUrl: './trips.html',
  styleUrl: './trips.css',
})
export class TripsComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly tripService = inject(TripService);
  protected readonly authService = inject(AuthService);

  protected readonly trips = signal<TripSummary[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly isFiltered = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly minDate = getTodayDateInputValue();

  protected readonly searchForm = this.fb.nonNullable.group({
    source: ['', [Validators.required, Validators.minLength(2)]],
    destination: ['', [Validators.required, Validators.minLength(2)]],
    travelDate: [getTodayDateInputValue(), [Validators.required]],
  });

  ngOnInit(): void {
    this.route.queryParamMap.subscribe((params) => {
      const source = params.get('source');
      const destination = params.get('destination');
      const travelDate = params.get('travelDate');

      if (source && destination && travelDate) {
        this.searchForm.setValue({ source, destination, travelDate });
        this.executeSearch(source, destination, travelDate);
      } else {
        this.loadAllTrips();
      }
    });
  }

  protected onSearch(): void {
    if (this.searchForm.invalid) {
      this.searchForm.markAllAsTouched();
      return;
    }

    const { source, destination, travelDate } = this.searchForm.getRawValue();
    this.executeSearch(source.trim(), destination.trim(), travelDate);
  }

  protected showAllUpcoming(): void {
    this.searchForm.reset({
      source: '',
      destination: '',
      travelDate: getTodayDateInputValue(),
    });
    this.loadAllTrips();
  }

  protected getDuration(departure: string, arrival: string): string {
    return formatDuration(departure, arrival);
  }

  private loadAllTrips(): void {
    this.isLoading.set(true);
    this.isFiltered.set(false);
    this.errorMessage.set(null);

    this.tripService.getTrips(false).subscribe({
      next: (data) => {
        this.trips.set(data);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.errorMessage.set(extractApiError(err, 'Unable to load trips.'));
        this.isLoading.set(false);
      },
    });
  }

  private executeSearch(source: string, destination: string, travelDate: string): void {
    this.isLoading.set(true);
    this.isFiltered.set(true);
    this.errorMessage.set(null);

    this.tripService.searchTrips({ source, destination, travelDate }).subscribe({
      next: (data) => {
        this.trips.set(data);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.trips.set([]);
        this.errorMessage.set(extractApiError(err, 'Unable to search trips.'));
        this.isLoading.set(false);
      },
    });
  }
}
