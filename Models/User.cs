// Models/User.cs

using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
// НЕ ДОЛЖНО быть: using Microsoft.AspNetCore.Identity; 

namespace HotelBookingSystem.Models
{
    public class User // Важно: не наследует от IdentityUser!
    {
        [Key]
        public int Id { get; set; } // Или string, если вы использовали Identity раньше

        [Required]
        public string Username { get; set; } = null!; // ВОЗВРАЩАЕМ ЭТО ПОЛЕ

        [Required]
        public string Email { get; set; } = null!;

        [Required]
        public string PasswordHash { get; set; } = null!;

        [Required]
        public string Role { get; set; } = "User"; // ВОЗВРАЩАЕМ ЭТО ПОЛЕ (для авторизации)

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // 🔑 НОВОЕ ПОЛЕ: Статус блокировки
        public bool IsBlocked { get; set; } = false;

        // Навигационные свойства
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}