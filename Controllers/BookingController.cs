// Controllers/BookingController.cs

using HotelBookingSystem; // Для локализации ошибок
using HotelBookingSystem.Data;
using HotelBookingSystem.Models; // 🔑 Теперь использует модель извне
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Security.Claims;
using System; // Добавлено, чтобы не зависеть от using в удаленной модели

namespace HotelBookingSystem.Controllers
{
    // Требуем аутентификации для бронирования
    [Authorize(Roles = "User,Blocked")]
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IStringLocalizer<SharedValidationResource> _localizer;

        public BookingController(ApplicationDbContext context, IStringLocalizer<SharedValidationResource> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        // GET: /Booking/Create/5
        public async Task<IActionResult> Create(int roomId)
        {
            var room = await _context.Rooms.FindAsync(roomId);

            if (room == null)
            {
                return NotFound();
            }

            // Используем BookingModel из HotelBookingSystem.Models
            var model = new BookingModel { RoomId = roomId, RoomName = room.Name, Price = room.Price };

            // Устанавливаем минимальную дату въезда - сегодня
            ViewBag.MinDate = DateTime.Today.ToString("yyyy-MM-dd");

            return View(model);
        }

        // POST: /Booking/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingModel model)
        {
            // Проверка, что даты корректны
            if (model.CheckInDate < DateTime.Today)
            {
                ModelState.AddModelError(nameof(model.CheckInDate), _localizer["CheckInDatePastError"]);
            }
            if (model.CheckOutDate <= model.CheckInDate)
            {
                ModelState.AddModelError(nameof(model.CheckOutDate), _localizer["CheckOutDateError"]);
            }

            if (ModelState.IsValid)
            {
                var room = await _context.Rooms.FindAsync(model.RoomId);
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

                if (room == null || userIdClaim == null)
                {
                    TempData["ErrorMessage"] = "Не удалось найти номер или пользователя.";
                    return RedirectToAction("Index", "Rooms");
                }

                // 1. ПРОВЕРКА ДОСТУПНОСТИ НОМЕРА
                var isAvailable = await CheckRoomAvailability(model.RoomId, model.CheckInDate, model.CheckOutDate);

                if (!isAvailable)
                {
                    ModelState.AddModelError(string.Empty, _localizer["RoomNotAvailable"]);
                    ViewBag.MinDate = DateTime.Today.ToString("yyyy-MM-dd");
                    return View(model);
                }

                // 2. РАСЧЕТ СТОИМОСТИ
                var numberOfNights = (decimal)(model.CheckOutDate - model.CheckInDate).TotalDays;
                var totalPrice = numberOfNights * room.Price;

                // 3. СОЗДАНИЕ И СОХРАНЕНИЕ БРОНИ
                var booking = new Booking
                {
                    RoomId = model.RoomId,
                    UserId = int.Parse(userIdClaim.Value),
                    CheckInDate = model.CheckInDate.Date,
                    CheckOutDate = model.CheckOutDate.Date,
                    TotalPrice = totalPrice
                };

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = _localizer["BookingSuccessMessage"].Value.Replace("{N}", room.Name).Replace("{P}", totalPrice.ToString("C"));
                return RedirectToAction("Index", "Rooms"); // Или на страницу подтверждения
            }

            ViewBag.MinDate = DateTime.Today.ToString("yyyy-MM-dd");
            return View(model);
        }

        // Вспомогательный метод для проверки доступности
        private async Task<bool> CheckRoomAvailability(int roomId, DateTime checkIn, DateTime checkOut)
        {
            var conflictingBookings = await _context.Bookings
                .Where(b => b.RoomId == roomId &&
                            // Проверка на пересечение дат
                            b.CheckInDate < checkOut &&
                            b.CheckOutDate > checkIn)
                .AnyAsync();

            return !conflictingBookings;
        }
    }
}