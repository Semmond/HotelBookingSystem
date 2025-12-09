using System.ComponentModel.DataAnnotations; // <-- ЭТО САМОЕ ГЛАВНОЕ!

namespace HotelBookingSystem.ViewModels
{
    // Модели должны быть в отдельном пространстве имен,
    // например, ViewModels, а не Controllers.


    public class LoginModel
    {
        // Добавлено = null! для устранения предупреждений о неинициализированных свойствах
        [Required(ErrorMessage = "RequiredEmail")]
        [EmailAddress(ErrorMessage = "InvalidEmail")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "RequiredPassword")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
    }

    public class RegisterModel
    {
        [Required(ErrorMessage = "RequiredLogin")]
        public string Username { get; set; } = null!;

        [Required(ErrorMessage = "RequiredEmail")]
        [EmailAddress(ErrorMessage = "InvalidEmail")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "RequiredPassword")]
        [MinLength(6, ErrorMessage = "MinLength")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "ConfirmPassword")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "PasswordsDontMatch")]
        public string ConfirmPassword { get; set; } = null!;
    }
}