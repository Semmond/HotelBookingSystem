using System.ComponentModel.DataAnnotations;

namespace HotelBookingSystem.Models
{
    public class Room
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название номера обязательно")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Цена обязательна")]
        [Range(1, 100000, ErrorMessage = "Цена от 1 до 100000")]
        public decimal Price { get; set; }

        public string Description { get; set; }
        public string ImageUrl { get; set; }
    }
}