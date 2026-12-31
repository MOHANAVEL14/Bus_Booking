import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../config/api.config';
import {
  Booking,
  BookingCancellationRequest,
  BookingCreateRequest,
} from '../models/booking.models';

@Injectable({ providedIn: 'root' })
export class BookingService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${API_BASE_URL}/bookings`;

  createBooking(payload: BookingCreateRequest): Observable<Booking> {
    return this.http.post<Booking>(this.baseUrl, payload);
  }

  getMyBookings(): Observable<Booking[]> {
    return this.http.get<Booking[]>(`${this.baseUrl}/mine`);
  }

  getBooking(bookingId: number): Observable<Booking> {
    return this.http.get<Booking>(`${this.baseUrl}/${bookingId}`);
  }

  cancelBooking(bookingId: number, payload: BookingCancellationRequest): Observable<Booking> {
    return this.http.post<Booking>(`${this.baseUrl}/${bookingId}/cancel`, payload);
  }
}
