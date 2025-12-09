using HotelBookingSystem.Models;
using Microsoft.AspNetCore.Identity; // Для IPasswordHasher
using Microsoft.EntityFrameworkCore;
using HotelBookingSystem.Data;
using System.Threading.Tasks;
using System;
using Microsoft.Extensions.DependencyInjection; // Опционально, если используете сложный Seeder

// Класс должен быть обернут. Ошибка CS8802, CS0106, CS1513 исправляются здесь.
public static class DbInitializer
{
    // Ошибка CS0103 исправляется здесь: константы должны быть внутри класса
    private const string AdminEmail = "admin123@hotel.com";
    private const string AdminUsername = "AdminUser";
    private const string AdminPassword = "ASD123";

    // ОБЯЗАТЕЛЬНО: Проверьте, что сигнатура соответствует Program.cs
    public static async Task InitializeAsync(ApplicationDbContext context, IPasswordHasher<User> passwordHasher)
    {
        // Проверяем, существует ли администратор
        if (!await context.Users.AnyAsync(u => u.Email == AdminEmail))
        {
            var adminUser = new User
            {
                // ИСПРАВЛЕНИЕ ПРЕДЫДУЩЕЙ ОШИБКИ: Используем Username
                Username = AdminUsername,
                Email = AdminEmail,
                Role = "Admin", // УСТАНОВКА РОЛИ АДМИНА
                CreatedAt = DateTime.Now
            };

            // Хешируем пароль
            adminUser.PasswordHash = passwordHasher.HashPassword(null!, AdminPassword);

            context.Users.Add(adminUser);
            await context.SaveChangesAsync();
        }
    }
}