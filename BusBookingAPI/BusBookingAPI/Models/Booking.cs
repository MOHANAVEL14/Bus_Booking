using System.ComponentModel.DataAnnotations;

namespace BusBookingAPI.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(36)]
        public string BookingReference { get; set; } = string.Empty;

        public int UserId { get; set; }

        public int BusTripId { get; set; }

        public decimal TotalAmount { get; set; }

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Confirmed";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? CancelledAt { get; set; }

        [MaxLength(500)]
        public string? CancellationReason { get; set; }

        public User User { get; set; } = null!;

        public BusTrip BusTrip { get; set; } = null!;

        public ICollection<BookingSeat> Seats { get; set; } = new List<BookingSeat>();
    }
}
