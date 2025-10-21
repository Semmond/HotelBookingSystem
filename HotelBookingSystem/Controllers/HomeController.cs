using HotelBookingSystem.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Http;

namespace HotelBookingSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            _logger.LogInformation("Посещение главной страницы. Время: {Time}", DateTime.Now);
            return View();
        }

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