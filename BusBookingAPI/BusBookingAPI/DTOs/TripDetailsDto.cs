namespace BusBookingAPI.DTOs
{
    public record TripDetailsDto(
        int TripId,
        BusDto Bus,
        string Source,
        string Destination,
        DateTimeOffset DepartureTime,
        DateTimeOffset ArrivalTime,
        decimal Fare,
        string Status,
        IReadOnlyList<string> AvailableSeatNumbers);
}
