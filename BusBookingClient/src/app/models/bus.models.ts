export interface Bus {
  id: number;
  registrationNumber: string;
  operatorName: string;
  busType: string;
  seatCapacity: number;
  isActive: boolean;
}

export interface BusWriteRequest {
  registrationNumber: string;
  operatorName: string;
  busType: string;
  seatCapacity: number;
  isActive: boolean;
}
