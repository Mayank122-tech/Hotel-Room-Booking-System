using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Models
{
    public class Room
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string? RoomNumber { get; set; }

        [Required]
        [StringLength(50)]
        public string? Type { get; set; } // e.g., Single, Double, Suite

        [Range(0, 100000)]
        public decimal PricePerNight { get; set; }

        public bool IsAvailable { get; set; } = true;
    }
}
