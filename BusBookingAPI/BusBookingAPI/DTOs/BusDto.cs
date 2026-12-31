namespace BusBookingAPI.DTOs
{
    public record BusDto(
        int Id,
        string RegistrationNumber,
        string OperatorName,
        string BusType,
        int SeatCapacity,
        bool IsActive);
}
