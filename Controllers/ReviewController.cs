using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelBookingSystem.Data;
using HotelBookingSystem.Models;
using System.Security.Claims;
using System;
using System.Threading.Tasks;

namespace HotelBookingSystem.Controllers
{
    // Защита: Только авторизованные пользователи могут использовать этот контроллер
    [Authorize]
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReviewController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: /Review/Submit (Обрабатывает форму отправки отзыва)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(Review review)
        {
            // 1. Получаем ID текущего пользователя из Claims
            // ClaimTypes.NameIdentifier теперь доступен благодаря обновлению AuthController.cs
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            // Проверка и парсинг ID
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                // Если по каким-то причинам ID не найден, возвращаем ошибку
                return Unauthorized();
            }

            if (ModelState.IsValid)
            {
                // 2. Заполняем обязательные поля модели Review
                review.UserId = userId;
                review.DateCreated = DateTime.Now;
                review.IsApproved = false; // Отзыв ждет модерации в Админ-панели

                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Ваш отзыв отправлен на модерацию!";
                return RedirectToAction("Index", "Home"); // Перенаправляем на главную
            }

            // Если валидация не прошла (например, пустой текст)
            TempData["ErrorMessage"] = "Ошибка при отправке отзыва. Убедитесь, что текст не пуст и не превышает лимит.";
            return RedirectToAction("Index", "Home");
        }
    }
}