using System.ComponentModel.DataAnnotations;
using System.Collections.Generic; // 🔑 Добавлено для ICollection<Review>
using System.ComponentModel.DataAnnotations.Schema; // Не обязательно, но полезно

namespace HotelBookingSystem.Models
{
    public class Room
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название номера обязательно")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Цена обязательна")]
        [Range(1, 100000, ErrorMessage = "Цена от 1 до 100000")]
        public decimal Price { get; set; }

        public int Capacity { get; set; }
        public bool IsAvailable { get; set; }

        public string Description { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;

        [Display(Name = "Максимальное количество гостей")]
        [Required]
        [Range(1, 10, ErrorMessage = "Количество гостей должно быть от 1 до 10")]
        public int MaxOccupancy { get; set; } 
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}