namespace BusBookingAPI.Models
{
    public class BookingSeat
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        public int TripSeatId { get; set; }

        public decimal FareAtBooking { get; set; }

        public Booking Booking { get; set; } = null!;

        public TripSeat TripSeat { get; set; } = null!;
    }
}
