using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // ОБЯЗАТЕЛЬНОЕ USING

namespace HotelBookingSystem.Models
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Выберите дату заезда")]
        [DataType(DataType.Date)]
        public DateTime CheckInDate { get; set; }

        [Required(ErrorMessage = "Выберите дату выезда")]
        [DataType(DataType.Date)]
        public DateTime CheckOutDate { get; set; }

        [Required]
        public int RoomId { get; set; }

        [Required]
        public int UserId { get; set; } // 🟢 Ссылка на ID пользователя (для БД)

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = "Pending";
        public DateTime DateCreated { get; set; } = DateTime.Now;

        public string RoomName { get; set; } = null!;

        // Навигационные свойства
        [ForeignKey("RoomId")]
        public Room Room { get; set; } = null!;

        [ForeignKey("UserId")]
        public User User { get; set; } = null!;
    }
}