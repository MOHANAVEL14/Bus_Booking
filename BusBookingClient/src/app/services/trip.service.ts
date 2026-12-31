import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../config/api.config';
import {
  TripDetails,
  TripSearchParams,
  TripSeat,
  TripSummary,
  TripWriteRequest,
} from '../models/trip.models';

@Injectable({ providedIn: 'root' })
export class TripService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${API_BASE_URL}/trips`;

  getTrips(includeAll = false): Observable<TripSummary[]> {
    const params = includeAll ? new HttpParams().set('includeAll', 'true') : undefined;
    return this.http.get<TripSummary[]>(this.baseUrl, { params });
  }

  searchTrips(query: TripSearchParams): Observable<TripSummary[]> {
    const params = new HttpParams()
      .set('source', query.source)
      .set('destination', query.destination)
      .set('travelDate', query.travelDate);
    return this.http.get<TripSummary[]>(`${this.baseUrl}/search`, { params });
  }

  getTrip(tripId: number): Observable<TripDetails> {
    return this.http.get<TripDetails>(`${this.baseUrl}/${tripId}`);
  }

  getTripSeats(tripId: number): Observable<TripSeat[]> {
    return this.http.get<TripSeat[]>(`${this.baseUrl}/${tripId}/seats`);
  }

  createTrip(payload: TripWriteRequest): Observable<TripDetails> {
    return this.http.post<TripDetails>(this.baseUrl, payload);
  }

  updateTrip(tripId: number, payload: TripWriteRequest): Observable<TripDetails> {
    return this.http.put<TripDetails>(`${this.baseUrl}/${tripId}`, payload);
  }
}
