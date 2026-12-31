import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../config/api.config';
import { Bus, BusWriteRequest } from '../models/bus.models';

@Injectable({ providedIn: 'root' })
export class BusService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${API_BASE_URL}/buses`;

  getBuses(): Observable<Bus[]> {
    return this.http.get<Bus[]>(this.baseUrl);
  }

  getBus(busId: number): Observable<Bus> {
    return this.http.get<Bus>(`${this.baseUrl}/${busId}`);
  }

  createBus(payload: BusWriteRequest): Observable<Bus> {
    return this.http.post<Bus>(this.baseUrl, payload);
  }

  updateBus(busId: number, payload: BusWriteRequest): Observable<Bus> {
    return this.http.put<Bus>(`${this.baseUrl}/${busId}`, payload);
  }

  deactivateBus(busId: number): Observable<boolean> {
    return this.http.delete<boolean>(`${this.baseUrl}/${busId}`);
  }
}
