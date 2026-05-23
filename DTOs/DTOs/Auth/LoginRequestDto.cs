using System.ComponentModel.DataAnnotations;

namespace ElectiveCourses.DTOs.Auth
{
    public class LoginRequestDto
    {
        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Некорректный формат email")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Пароль обязателен")]
        public string Password { get; set; } = null!;
    }
}