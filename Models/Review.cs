// Models/Review.cs

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBookingSystem.Models
{
    public class Review
    {
        [Key]
        public int Id { get; set; }


        [Required(ErrorMessage = "RatingRequired")]
        [Range(1, 5, ErrorMessage = "RatingRange")] // Оценка должна быть от 1 до 5
        public int Rating { get; set; }
        // =========================================================

        [Required(ErrorMessage = "ReviewTextRequired")] // Ключ для локализации
        [MaxLength(500)]
        public string Text { get; set; } = null!; // Оставим Text как non-nullable, т.к. он обязателен

        public DateTime DateCreated { get; set; }

        public bool IsApproved { get; set; } = false; // По умолчанию отзыв ждет модерации


        // Внешний ключ для связи с номером, о котором отзыв. RoomId и UserId остаются обязательными (int).
        public int RoomId { get; set; }

        [ForeignKey("RoomId")]
        // 🔑 ИСПРАВЛЕНИЕ: Делаем навигационное свойство nullable.
        // Это говорит MVC, что его не нужно валидировать при POST-запросе.
        public Room? Room { get; set; }

        public int UserId { get; set; }

        [ForeignKey("UserId")]
        // 🔑 ИСПРАВЛЕНИЕ: Делаем навигационное свойство nullable.
        public User? User { get; set; }
    }
}