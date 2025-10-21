using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace HotelBookingSystem.Controllers
{
    public class AuthController : Controller
    {
        private readonly ILogger<AuthController> _logger;

        public AuthController(ILogger<AuthController> logger)
        {
            _logger = logger;
        }

        // GET: /Auth/Login
        public IActionResult Login()
        {
            _logger.LogInformation("Открыта страница входа");
            return View();
        }

        // GET: /Auth/Register
        public IActionResult Register()
        {
            _logger.LogInformation("Открыта страница регистрации");
            return View();
        }

        // POST: /Auth/Login
        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            _logger.LogInformation("Попытка входа: {Email}", model.Email);

            if (ModelState.IsValid)
            {
                // Простая аутентификация (в реальном проекте - проверка в БД)
                if (!string.IsNullOrEmpty(model.Email) && !string.IsNullOrEmpty(model.Password))
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, model.Email),
                        new Claim(ClaimTypes.Email, model.Email)
                    };

                    var identity = new ClaimsIdentity(claims, "CookieAuth");
                    var principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync("CookieAuth", principal);

                    _logger.LogInformation("Успешный вход: {Email}", model.Email);
                    return RedirectToAction("Index", "Rooms");
                }

                ModelState.AddModelError("", "Неверные учетные данные");
            }

            return View(model);
        }

        // POST: /Auth/Register
        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            _logger.LogInformation("Попытка регистрации: {Email}", model.Email);

            if (ModelState.IsValid)
            {
                // Простая регистрация (в реальном проекте - сохранение в БД)
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, model.Email),
                    new Claim(ClaimTypes.Email, model.Email)
                };

                var identity = new ClaimsIdentity(claims, "CookieAuth");
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync("CookieAuth", principal);

                _logger.LogInformation("Успешная регистрация: {Email}", model.Email);
                return RedirectToAction("Index", "Rooms");
            }

            return View(model);
        }

        // POST: /Auth/Logout
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            _logger.LogInformation("Выход пользователя");
            return RedirectToAction("Index", "Home");
        }
    }

    public class LoginModel
    {
        [Required(ErrorMessage = "EmailRequired")]
        [EmailAddress(ErrorMessage = "EmailInvalid")]
        public string Email { get; set; }

        [Required(ErrorMessage = "PasswordRequired")]
        public string Password { get; set; }
    }

    public class RegisterModel
    {
        [Required(ErrorMessage = "EmailRequired")]
        [EmailAddress(ErrorMessage = "EmailInvalid")]
        public string Email { get; set; }

        [Required(ErrorMessage = "PasswordRequired")]
        [MinLength(6, ErrorMessage = "PasswordMinLength")]
        public string Password { get; set; }

        [Required(ErrorMessage = "ConfirmPasswordRequired")]
        [Compare("Password", ErrorMessage = "PasswordsDoNotMatch")]
        public string ConfirmPassword { get; set; }
    }
}