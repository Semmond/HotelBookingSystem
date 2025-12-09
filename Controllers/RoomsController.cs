// RoomsController.cs

using HotelBookingSystem.Data;
using HotelBookingSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic; // Для использования List<T>

namespace HotelBookingSystem.Controllers
{
    public class RoomsController : Controller
    {
        private readonly ApplicationDbContext _context;
        // 🔑 Добавляем IStringLocalizer для сообщений TempData
        private readonly IStringLocalizer<SharedValidationResource> _localizer; 

        public RoomsController(ApplicationDbContext context, IStringLocalizer<SharedValidationResource> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        private async Task<bool> IsCurrentUserBlocked()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return false;
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return false;
            }

            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId);

            return user?.IsBlocked ?? false;
        }

        public async Task<IActionResult> Index(RoomFilterViewModel filter)
        {
            var roomsQuery = _context.Rooms
                                     .Where(r => r.IsAvailable) // По умолчанию только доступные
                                     .AsQueryable();

            // 1. ФИЛЬТР ПО ПОИСКОВОМУ ЗАПРОСУ (SearchTerm)
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.Trim().ToLower();
                roomsQuery = roomsQuery.Where(r =>
                    r.Name.ToLower().Contains(term) ||
                    r.Description.ToLower().Contains(term));
            }

            // 2. ФИЛЬТР ПО ЦЕНЕ
            if (filter.MinPrice.HasValue)
            {
                roomsQuery = roomsQuery.Where(r => r.Price >= filter.MinPrice.Value);
            }
            if (filter.MaxPrice.HasValue)
            {
                roomsQuery = roomsQuery.Where(r => r.Price <= filter.MaxPrice.Value);
            }

            // 3. ФИЛЬТР ПО ГОСТЯМ
            if (filter.MaxGuests.HasValue && filter.MaxGuests.Value > 0)
            {
                roomsQuery = roomsQuery.Where(r => r.MaxOccupancy >= filter.MaxGuests.Value);
            }

            // 4. СОРТИРОВКА
            roomsQuery = filter.SortOrder switch
            {
                "price_asc" => roomsQuery.OrderBy(r => r.Price),
                "price_desc" => roomsQuery.OrderByDescending(r => r.Price),
                _ => roomsQuery.OrderBy(r => r.Name),
            };

            // Передаем текущие критерии обратно в View
            ViewBag.CurrentFilter = filter;
            
            var rooms = await roomsQuery.ToListAsync();
            return View(rooms);
        }


        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            
            // 🔑 Улучшенная загрузка: Загружаем все отзывы и их пользователей
            var room = await _context.Rooms
                // Загружаем ВСЕ отзывы для комнаты
                .Include(r => r.Reviews)
                // Загружаем пользователей для ВСЕХ отзывов
                .ThenInclude(r => r.User) 
                .FirstOrDefaultAsync(m => m.Id == id);

            if (room == null)
            {
                return NotFound();
            }

            // Отфильтровываем одобренные отзывы и сортируем их в коде, чтобы не усложнять Include
            room.Reviews = room.Reviews
                               .Where(rev => rev.IsApproved)
                               .OrderByDescending(rev => rev.DateCreated)
                               .ToList();



            if (User.Identity.IsAuthenticated)
            {
                ViewBag.IsBlocked = await IsCurrentUserBlocked();
            }
            else
            {
                ViewBag.IsBlocked = false;
            }

            return View(room);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize] 
        public async Task<IActionResult> SubmitReview([Bind("RoomId, Rating, Text")] Review review)
        {
            // 🔑 ПРОВЕРКА БЛОКИРОВКИ
            if (await IsCurrentUserBlocked())
            {
                // Используем локализатор
                TempData["ErrorMessage"] = _localizer["AccountBlockedMessage"].Value; 
                return RedirectToAction("Details", new { id = review.RoomId });
            }

            // 🔑 Убедимся, что RoomId всегда заполнен, если валидация провалится
            int roomId = review.RoomId; 

            if (ModelState.IsValid)
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Unauthorized();
                }

                review.UserId = userId;
                review.DateCreated = DateTime.Now;
                review.IsApproved = false; // Отзыв ждет одобрения администратора

                if (!await _context.Rooms.AnyAsync(r => r.Id == review.RoomId))
                {
                    TempData["ErrorMessage"] = _localizer["RoomNotFoundReviewError"].Value;
                    return RedirectToAction(nameof(Index));
                }

                _context.Add(review);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = _localizer["ReviewSubmittedSuccess"].Value;

                return RedirectToAction("Details", new { id = review.RoomId });
            }

            TempData["ErrorMessage"] = _localizer["ReviewSubmitGenericError"].Value;

            if (roomId > 0)
            {
                return RedirectToAction("Details", new { id = roomId });
            }

            return RedirectToAction(nameof(Index));
        }




        // GET: /Rooms/Manage
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Manage()
        {
            var rooms = await _context.Rooms.ToListAsync();
            return View(rooms);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Room room)
        {
            if (ModelState.IsValid)
            {
                _context.Add(room);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = _localizer["RoomCreatedSuccess"].Value;
                return RedirectToAction(nameof(Manage));
            }
            return View(room);
        }


        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var room = await _context.Rooms.FindAsync(id);
            if (room == null)
            {
                return NotFound();
            }
            return View(room);
        }

      
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Room room)
        {
            if (id != room.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(room);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Rooms.Any(e => e.Id == room.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["SuccessMessage"] = _localizer["RoomUpdatedSuccess"].Value;
                return RedirectToAction(nameof(Manage));
            }
            return View(room);
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room != null)
            {
                _context.Rooms.Remove(room);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = _localizer["RoomDeletedSuccess"].Value;
            }
            return RedirectToAction(nameof(Manage));
        }
    }
}