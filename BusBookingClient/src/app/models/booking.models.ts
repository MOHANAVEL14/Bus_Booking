import { Bus } from './bus.models';

export interface BookingTrip {
  tripId: number;
  bus: Bus;
  source: string;
  destination: string;
  departureTime: string;
  arrivalTime: string;
}

export interface Booking {
  id: number;
  bookingReference: string;
  status: string;
  totalAmount: number;
  createdAt: string;
  cancelledAt: string | null;
  cancellationReason: string | null;
  trip: BookingTrip;
  seatNumbers: string[];
}

export interface BookingCreateRequest {
  busTripId: number;
  tripSeatIds: number[];
}

export interface BookingCancellationRequest {
  reason?: string;
}
