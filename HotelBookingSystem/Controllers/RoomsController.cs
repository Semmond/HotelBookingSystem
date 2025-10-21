using HotelBookingSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using System.Linq;

namespace HotelBookingSystem.Controllers
{
    [Authorize] // Только авторизованные пользователи
    public class RoomsController : Controller
    {
        private readonly ILogger<RoomsController> _logger;

        // Временное хранилище (потом заменим на БД)
        private static List<Room> _rooms = new List<Room>
        {
            new Room { Id = 1, Name = "Стандартный номер", Price = 2500, Description = "Уютный номер с одной кроватью", ImageUrl = "/images/room1.jpg" },
            new Room { Id = 2, Name = "Люкс", Price = 5000, Description = "Просторный номер с видом на море", ImageUrl = "/images/room2.jpg" },
            new Room { Id = 3, Name = "Президентский люкс", Price = 10000, Description = "Роскошный номер с джакузи", ImageUrl = "/images/room3.jpg" }
        };

        // Хранилище бронирований
        private static List<Booking> _bookings = new List<Booking>();

        // Добавляем логгер в конструктор
        public RoomsController(ILogger<RoomsController> logger)
        {
            _logger = logger;
        }

        // GET: /Rooms
        public IActionResult Index()
        {
            _logger.LogInformation("RoomsController: Показ списка номеров. Всего номеров: {RoomCount}", _rooms.Count);
            return View(_rooms);
        }

        // GET: /Rooms/Details/1
        public IActionResult Details(int id)
        {
            _logger.LogInformation("RoomsController: Запрос деталей номера ID: {RoomId}", id);

            var room = _rooms.Find(r => r.Id == id);
            if (room == null)
            {
                _logger.LogWarning("RoomsController: Номер с ID {RoomId} не найден", id);
                return NotFound();
            }

            _logger.LogInformation("RoomsController: Найден номер '{RoomName}' (ID: {RoomId})", room.Name, room.Id);
            return View(room);
        }

        // GET: /Rooms/Book/1
        public IActionResult Book(int id)
        {
            _logger.LogInformation("RoomsController: Начало бронирования номера ID: {RoomId}, пользователь: {User}",
                id, User.Identity.Name);

            var room = _rooms.Find(r => r.Id == id);
            if (room == null)
            {
                _logger.LogWarning("RoomsController: Номер с ID {RoomId} не найден для бронирования", id);
                return NotFound();
            }

            _logger.LogInformation("RoomsController: Открыта форма бронирования номера '{RoomName}'", room.Name);
            var booking = new Booking { RoomId = id };
            return View(booking);
        }

        // POST: /Rooms/Book
        [HttpPost]
        [Authorize]
        public IActionResult Book(Booking booking)
        {
            _logger.LogInformation("RoomsController: Отправка формы бронирования. Комната: {RoomId}, пользователь: {User}",
                booking.RoomId, User.Identity.Name);

            if (ModelState.IsValid)
            {
                // Сохраняем бронирование
                booking.Id = _bookings.Count + 1;
                booking.UserEmail = User.Identity.Name;
                booking.Status = "Подтверждено";
                _bookings.Add(booking);

                _logger.LogInformation("RoomsController: Бронирование создано успешно. ID: {BookingId}, комната: {RoomId}, пользователь: {User}",
                    booking.Id, booking.RoomId, User.Identity.Name);

                TempData["SuccessMessage"] = "Бронирование успешно создано!";
                return RedirectToAction("MyBookings");
            }

            _logger.LogWarning("RoomsController: Ошибка валидации при бронировании. Пользователь: {User}, ошибки: {ErrorCount}",
                User.Identity.Name, ModelState.ErrorCount);
            return View(booking);
        }

        [Authorize]
        public IActionResult MyBookings()
        {
            var userBookings = _bookings.Where(b => b.UserEmail == User.Identity.Name).ToList();

            _logger.LogInformation("RoomsController: Пользователь {User} просматривает свои бронирования. Найдено: {BookingCount}",
                User.Identity.Name, userBookings.Count);

            return View(userBookings);
        }
    }
}