using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelBookingSystem.Data;
using HotelBookingSystem.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace HotelBookingSystem.Controllers
{
    // Добавлен атрибут [Authorize] для доступа только администраторам
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Admin
        public IActionResult Index()
        {
            return View();
        }

        // ------------------------------------------------------------------
        // --- ФУНКЦИОНАЛ УПРАВЛЕНИЯ ОТЗЫВАМИ ---
        // ------------------------------------------------------------------

        // ... (ManageReviews, ApproveReview, DeleteReview остаются без изменений) ...

        // GET: /Admin/ManageReviews
        public async Task<IActionResult> ManageReviews()
        {
            var reviews = await _context.Reviews
                .Include(r => r.User) // Загружаем данные пользователя
                .Include(r => r.Room)
                .OrderByDescending(r => r.DateCreated)
                .ToListAsync();

            return View(reviews);
        }

        // POST: /Admin/ApproveReview/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveReview(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
            {
                TempData["ErrorMessage"] = "Отзыв не найден.";
                return RedirectToAction(nameof(ManageReviews));
            }

            review.IsApproved = true;
            _context.Update(review);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Отзыв успешно одобрен и будет отображаться на главной странице.";
            return RedirectToAction(nameof(ManageReviews));
        }

        // POST: /Admin/DeleteReview/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review != null)
            {
                _context.Reviews.Remove(review);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Отзыв успешно удален.";
            }
            return RedirectToAction(nameof(ManageReviews));
        }

        // ------------------------------------------------------------------
        // --- ФУНКЦИОНАЛ УПРАВЛЕНИЯ ПОЛЬЗОВАТЕЛЯМИ ---
        // ------------------------------------------------------------------

        // GET: /Admin/ManageUsers
        public async Task<IActionResult> ManageUsers()
        {
            // Получаем всех пользователей, кроме самого администратора
            var users = await _context.Users
                .Where(u => u.Role != "Admin")
                .OrderBy(u => u.Username)
                .ToListAsync();

            return View(users);
        }

        // ------------------------------------------------------------------
        // 🔑 НОВЫЙ ФУНКЦИОНАЛ: БЛОКИРОВКА ПОЛЬЗОВАТЕЛЯ
        // ------------------------------------------------------------------

        // POST: /Admin/BlockUser/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BlockUser(int id)
        {
            return await SetBlockStatus(id, true);
        }

        // POST: /Admin/UnblockUser/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UnblockUser(int id)
        {
            return await SetBlockStatus(id, false);
        }

        private async Task<IActionResult> SetBlockStatus(int id, bool isBlocked)
        {
            var user = await _context.Users.FindAsync(id);
            string action = isBlocked ? "заблокирован" : "разблокирован";

            // Проверка, чтобы не изменять администратора
            if (user == null || user.Role == "Admin")
            {
                TempData["ErrorMessage"] = "Действие невозможно (пользователь не найден или является администратором).";
                return RedirectToAction(nameof(ManageUsers));
            }

            if (user.IsBlocked == isBlocked)
            {
                // Не меняем статус, если он уже такой
                TempData["WarningMessage"] = $"Пользователь {user.Username} уже был {action}.";
            }
            else
            {
                user.IsBlocked = isBlocked;
                // Сбрасываем роль, если вы ранее использовали Role="Blocked"
                if (isBlocked == false)
                {
                    user.Role = "User";
                }

                _context.Update(user);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Пользователь **{user.Username}** успешно {action}.";
            }

            return RedirectToAction(nameof(ManageUsers));
        }

        // ------------------------------------------------------------------
        // ⚠️ УДАЛЕННЫЙ/НЕНУЖНЫЙ МЕТОД (так как IsBlocked управляет блокировкой)
        // ------------------------------------------------------------------
        // Мы удалим логику SetUserRole, так как теперь блокировка управляется полем IsBlocked, 
        // а не ролью "Blocked". Если вам нужен SetUserRole для чего-то еще, кроме Admin/User, 
        // его нужно будет пересмотреть. В рамках задачи блокировки он не нужен.
        /*
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetUserRole(int id, string newRole)
        {
            // ... (Удалено или пересмотрено) ...
        }
        */

        // ------------------------------------------------------------------

        // POST: /Admin/DeleteUser/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users
                .Include(u => u.Reviews)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user != null)
            {
                // ИСПРАВЛЕНО: Убедимся, что сравниваем string со string
                if (user.Role == "Admin")
                {
                    TempData["ErrorMessage"] = "Невозможно удалить учетную запись администратора.";
                    return RedirectToAction(nameof(ManageUsers));
                }

                // Удаление связанных отзывов перед удалением пользователя
                _context.Reviews.RemoveRange(user.Reviews);

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Пользователь {user.Username} и его данные успешно удалены.";
            }
            return RedirectToAction(nameof(ManageUsers));
        }
    }
}