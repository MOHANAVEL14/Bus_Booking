using System.ComponentModel.DataAnnotations;

namespace BusBookingAPI.DTOs
{
    public class TripWriteDto
    {
        [Range(1, int.MaxValue)]
        public int BusId { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Source { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Destination { get; set; } = string.Empty;

        public DateTimeOffset DepartureTime { get; set; }

        public DateTimeOffset ArrivalTime { get; set; }

        [Range(typeof(decimal), "0.01", "1000000")]
        public decimal Fare { get; set; }

        [Required]
        [RegularExpression("Scheduled|Cancelled|Completed")]
        public string Status { get; set; } = "Scheduled";
    }
}
