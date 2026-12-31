namespace BusBookingAPI.DTOs
{
    public record TripSummaryDto(
        int TripId,
        int BusId,
        string RegistrationNumber,
        string OperatorName,
        string BusType,
        string Source,
        string Destination,
        DateTimeOffset DepartureTime,
        DateTimeOffset ArrivalTime,
        decimal Fare,
        int AvailableSeats,
        string Status);

    public record TripSeatDto(
        int Id,
        string SeatNumber,
        bool IsAvailable);
}
