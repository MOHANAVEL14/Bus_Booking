using System.ComponentModel.DataAnnotations;

namespace BusBookingAPI.DTOs
{
    public class BookingCancellationDto
    {
        [StringLength(500)]
        public string? Reason { get; set; }
    }
}
