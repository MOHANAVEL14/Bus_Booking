using System.ComponentModel.DataAnnotations;

namespace BusBookingAPI.Models
{
    public class BusTrip
    {
        public int Id { get; set; }

        public int BusId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Source { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Destination { get; set; } = string.Empty;

        public DateTimeOffset DepartureTime { get; set; }

        public DateTimeOffset ArrivalTime { get; set; }

        public decimal Fare { get; set; }

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Scheduled";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Bus Bus { get; set; } = null!;

        public ICollection<TripSeat> Seats { get; set; } = new List<TripSeat>();

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
