using System.ComponentModel.DataAnnotations;

namespace BusBookingAPI.DTOs
{
    public class BookingCreateDto
    {
        [Range(1, int.MaxValue)]
        public int BusTripId { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Select at least one seat.")]
        public List<int> TripSeatIds { get; set; } = [];
    }
}
