using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using HotelBookingSystem.Data;
using HotelBookingSystem.Models;
using Microsoft.Extensions.Localization;
using HotelBookingSystem;
using System.Collections.Generic;
using System;
using HotelBookingSystem.ViewModels;

namespace HotelBookingSystem.Controllers
{
    public class AuthController : Controller
    {
        private readonly ILogger<AuthController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IStringLocalizer<SharedValidationResource> _localizer;

        public AuthController(ILogger<AuthController> logger,
                              ApplicationDbContext context,
                              IPasswordHasher<User> passwordHasher,
                              IStringLocalizer<SharedValidationResource> localizer)
        {
            _logger = logger;
            _context = context;
            _passwordHasher = passwordHasher;
            _localizer = localizer;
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

        // POST: /Auth/Login (Безопасная проверка пароля)
        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            _logger.LogInformation("Попытка входа: {Email}", model.Email);

            if (ModelState.IsValid)
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);

                if (user != null)
                {
                    var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);

                    if (result == PasswordVerificationResult.Success)
                    {
                        var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                            new Claim(ClaimTypes.Name, user.Username),
                            new Claim(ClaimTypes.Email, user.Email),
                            new Claim(ClaimTypes.Role, user.Role)
                        };

                        // ИСПРАВЛЕНО: Правильный конструктор ClaimsIdentity (claims, scheme)
                        var identity = new ClaimsIdentity(claims, "CookieAuth");
                        var principal = new ClaimsPrincipal(identity);

                        await HttpContext.SignInAsync("CookieAuth", principal);

                        _logger.LogInformation("Успешный вход: {Email} с ролью {Role}", model.Email, user.Role);
                        return RedirectToAction("Index", "Rooms");
                    }
                }

                // Перевод ошибки: "Неверные учетные данные"
                ModelState.AddModelError("", _localizer["InvalidCredentials"]);
            }

            return View(model);
        }

        // POST: /Auth/Register (Сохранение в БД и хеширование)
        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            _logger.LogInformation("Попытка регистрации: {Email}", model.Email);

            if (ModelState.IsValid)
            {
                // Проверка на существование пользователя
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == model.Email || u.Username == model.Username);

                if (existingUser != null)
                {
                    // Перевод ошибки: "Пользователь уже зарегистрирован"
                    ModelState.AddModelError(string.Empty, _localizer["UserAlreadyExists"]);
                    return View(model);
                }

                // Хеширование пароля и создание объекта
                var newUser = new User
                {
                    Username = model.Username,
                    Email = model.Email,
                    PasswordHash = _passwordHasher.HashPassword(null!, model.Password),
                    CreatedAt = DateTime.Now,
                    Role = "User" // Роль по умолчанию
                };

                // Сохранение в БД
                _context.Users.Add(newUser);
                await _context.SaveChangesAsync();

                // Автоматический вход
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, newUser.Id.ToString()),
                    new Claim(ClaimTypes.Name, newUser.Username),
                    new Claim(ClaimTypes.Email, newUser.Email),
                    new Claim(ClaimTypes.Role, newUser.Role)
                };

                // ИСПРАВЛЕНО: Правильный конструктор ClaimsIdentity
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
}