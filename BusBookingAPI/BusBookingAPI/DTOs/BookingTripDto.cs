namespace BusBookingAPI.DTOs
{
    public record BookingTripDto(
        int TripId,
        BusDto Bus,
        string Source,
        string Destination,
        DateTimeOffset DepartureTime,
        DateTimeOffset ArrivalTime);
}
