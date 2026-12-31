import { Bus } from './bus.models';

export interface TripSummary {
  tripId: number;
  busId: number;
  registrationNumber: string;
  operatorName: string;
  busType: string;
  source: string;
  destination: string;
  departureTime: string;
  arrivalTime: string;
  fare: number;
  availableSeats: number;
  status?: string;
}

export interface TripDetails {
  tripId: number;
  bus: Bus;
  source: string;
  destination: string;
  departureTime: string;
  arrivalTime: string;
  fare: number;
  status: string;
  availableSeatNumbers: string[];
}

export interface TripSeat {
  id: number;
  seatNumber: string;
  isAvailable: boolean;
}

export interface TripSearchParams {
  source: string;
  destination: string;
  travelDate: string;
}

export interface TripWriteRequest {
  busId: number;
  source: string;
  destination: string;
  departureTime: string;
  arrivalTime: string;
  fare: number;
  status: 'Scheduled' | 'Cancelled' | 'Completed';
}
