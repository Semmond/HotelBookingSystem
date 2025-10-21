using System.ComponentModel.DataAnnotations;

namespace HotelBookingSystem.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Выберите дату заезда")]
        public DateTime CheckIn { get; set; }

        [Required(ErrorMessage = "Выберите дату выезда")]
        public DateTime CheckOut { get; set; }

        [Required(ErrorMessage = "Выберите номер")]
        public int RoomId { get; set; }

        public string UserEmail { get; set; }
        public string Status { get; set; } = "Pending";
    }
}