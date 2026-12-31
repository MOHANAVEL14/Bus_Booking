using System.ComponentModel.DataAnnotations;

namespace BusBookingAPI.DTOs
{
    public class TripSearchDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Source { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Destination { get; set; } = string.Empty;

        [Required]
        public DateOnly TravelDate { get; set; }
    }
}
