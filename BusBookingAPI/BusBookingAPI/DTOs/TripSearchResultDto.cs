namespace BusBookingAPI.DTOs
{
    public record TripSearchResultDto(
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
        int AvailableSeats);
}
