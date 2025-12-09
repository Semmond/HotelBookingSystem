using HotelBookingSystem.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Http;
using HotelBookingSystem.Data; // Добавлено для доступа к БД
using Microsoft.EntityFrameworkCore; // Добавлено для методов Linq (Include, ToListAsync)
using System.Linq;
using System.Threading.Tasks;
using System; // Добавлено для DateTime

namespace HotelBookingSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context; // 🔑 Поле для контекста БД

        // 🔑 Конструктор: Добавлено внедрение ApplicationDbContext
        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context; // Инициализация контекста
        }

        public IActionResult Index()
        {
            _logger.LogInformation("Посещение главной страницы. Время: {Time}", DateTime.Now);
            return View();
        }

        // ------------------------------------------------------------------
        // --- ФУНКЦИОНАЛ ОТЗЫВОВ (ДЛЯ AJAX-РОТАЦИИ) ---
        // ------------------------------------------------------------------

        // GET: /Home/GetApprovedReviews
        [HttpGet]
        public async Task<IActionResult> GetApprovedReviews()
        {
            var reviews = await _context.Reviews
                .Where(r => r.IsApproved) // Выбираем только одобренные отзывы
                .Include(r => r.User)
                .Include(r => r.Room)
                .OrderByDescending(r => r.DateCreated)
                .Take(10) // Ограничиваем количество отзывов для ротации
                .Select(r => new // Проекция в анонимный объект
                {
                    Rating = r.Rating,
                    Text = r.Text,
                    // Обработка возможного null, хотя в идеале User и Room не должны быть null
                    UserName = r.User != null ? r.User.Username : "Аноним",
                    RoomName = r.Room != null ? r.Room.Name : "N/A",
                    DateCreated = r.DateCreated.ToString("dd.MM.yyyy")
                })
                .ToListAsync();

            // Возвращаем данные в формате JSON для обработки на клиенте
            return Json(reviews);
        }

        // ------------------------------------------------------------------
        // --- СТАНДАРТНЫЕ МЕТОДЫ ---
        // ------------------------------------------------------------------

        public IActionResult Privacy()
        {
            _logger.LogInformation("Посещение страницы конфиденциальности");
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            _logger.LogError("Произошла ошибка в приложении. RequestId: {RequestId}",
                Activity.Current?.Id ?? HttpContext.TraceIdentifier);
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public async Task<IActionResult> Logout()
        {
            var userName = User.Identity.Name ?? "Anonymous";
            _logger.LogInformation("Выход пользователя: {UserName}", userName);

            await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult SetLanguage(string culture, string returnUrl)
        {
            _logger.LogInformation("Смена языка: {Culture}, ReturnUrl: {ReturnUrl}", culture, returnUrl);

            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    Path = "/"
                }
            );

            return LocalRedirect(returnUrl ?? "/");
        }
    }
}