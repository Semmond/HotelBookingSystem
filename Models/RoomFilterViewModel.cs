// Models/RoomFilterViewModel.cs

namespace HotelBookingSystem.Models
{
    public class RoomFilterViewModel
    {
        // Основные поля для фильтрации
        public string? SearchTerm { get; set; } // Поиск по названию/описанию
        public decimal? MinPrice { get; set; }  // Минимальная цена
        public decimal? MaxPrice { get; set; }  // Максимальная цена
        public int? MaxGuests { get; set; }     // Максимальное количество гостей

        // Дополнительные поля для удобства
        public bool OnlyAvailable { get; set; } = true; // По умолчанию показываем только доступные

        // Поле для сортировки (например, по цене или рейтингу)
        public string? SortOrder { get; set; }
    }
}