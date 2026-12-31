using System.ComponentModel.DataAnnotations;

namespace BusBookingAPI.DTOs
{
    public class BusWriteDto
    {
        [Required]
        [StringLength(20, MinimumLength = 2)]
        public string RegistrationNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(150, MinimumLength = 2)]
        public string OperatorName { get; set; } = string.Empty;

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string BusType { get; set; } = string.Empty;

        [Range(1, 200)]
        public int SeatCapacity { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
