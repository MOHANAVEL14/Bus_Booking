import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { TripSummary } from '../../models/trip.models';
import { AuthService } from '../../services/auth.service';
import { extractApiError } from '../../services/error-utils';
import { TripService } from '../../services/trip.service';
import { formatDuration, getTodayDateInputValue } from '../../utils/trip-format';

@Component({
  selector: 'app-home',
  imports: [ReactiveFormsModule, RouterLink, CurrencyPipe, DatePipe],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class HomeComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly tripService = inject(TripService);
  protected readonly authService = inject(AuthService);

  protected readonly trips = signal<TripSummary[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly accessDenied = signal(false);
  protected readonly minDate = getTodayDateInputValue();

  protected readonly searchForm = this.fb.nonNullable.group({
    source: ['', [Validators.required, Validators.minLength(2)]],
    destination: ['', [Validators.required, Validators.minLength(2)]],
    travelDate: [getTodayDateInputValue(), [Validators.required]],
  });

  ngOnInit(): void {
    this.route.queryParamMap.subscribe((params) => {
      this.accessDenied.set(params.get('access') === 'denied');
    });

    this.loadUpcomingTrips();
  }

  protected loadUpcomingTrips(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);
    this.tripService.getTrips(false).subscribe({
      next: (data) => {
        this.trips.set(data.slice(0, 6));
        this.isLoading.set(false);
      },
      error: (err) => {
        this.errorMessage.set(extractApiError(err, 'Unable to load upcoming trips.'));
        this.isLoading.set(false);
      },
    });
  }

  protected onSearch(): void {
    if (this.searchForm.invalid) {
      this.searchForm.markAllAsTouched();
      return;
    }

    const { source, destination, travelDate } = this.searchForm.getRawValue();
    this.router.navigate(['/trips'], {
      queryParams: {
        source: source.trim(),
        destination: destination.trim(),
        travelDate,
      },
    });
  }

  protected getDuration(departure: string, arrival: string): string {
    return formatDuration(departure, arrival);
  }
}
