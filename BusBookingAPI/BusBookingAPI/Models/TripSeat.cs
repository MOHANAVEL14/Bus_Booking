using System.ComponentModel.DataAnnotations;

namespace BusBookingAPI.Models
{
    public class TripSeat
    {
        public int Id { get; set; }

        public int BusTripId { get; set; }

        [Required]
        [MaxLength(10)]
        public string SeatNumber { get; set; } = string.Empty;

        public BusTrip BusTrip { get; set; } = null!;

        public ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();
    }
}
