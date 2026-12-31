using System.ComponentModel.DataAnnotations;

namespace BusBookingAPI.Models
{
    public class Bus
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string RegistrationNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string OperatorName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string BusType { get; set; } = string.Empty;

        [Range(1, 200)]
        public int SeatCapacity { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<BusTrip> Trips { get; set; } = new List<BusTrip>();
    }
}
