namespace BusBookingAPI.DTOs
{
    public record BookingDto(
        int Id,
        string BookingReference,
        string Status,
        decimal TotalAmount,
        DateTime CreatedAt,
        DateTime? CancelledAt,
        string? CancellationReason,
        BookingTripDto Trip,
        IReadOnlyList<string> SeatNumbers);
}
