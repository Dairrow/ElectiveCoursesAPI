using ElectiveCourses.Data.Entities;
using ElectiveCourses.DTOs.Auth;
using ElectiveCourses.Services.Helpers;
using ElectiveCourses.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace ElectiveCourses.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly JwtTokenGenerator _tokenGenerator;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            JwtTokenGenerator tokenGenerator,
            ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _tokenGenerator = tokenGenerator;
            _logger = logger;
        }

        public async Task<TokenResponseDto> RegisterAsync(RegisterRequestDto dto)
        {
            _logger.LogInformation("Регистрация пользователя {Username}", dto.Username);

            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
                throw new InvalidOperationException("Пользователь с таким email уже существует");

            var user = new ApplicationUser
            {
                UserName = dto.Username,
                Email = dto.Email,
                FullName = dto.FullName
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogError("Ошибка регистрации: {Errors}", errors);
                throw new InvalidOperationException($"Ошибка регистрации: {errors}");
            }

            await _userManager.AddToRoleAsync(user, "Admin");

            var token = _tokenGenerator.GenerateToken(user.Id, user.Email!, "Admin", user.FullName);
            return new TokenResponseDto
            {
                Token = token,
                Expiration = DateTime.UtcNow.AddMinutes(60)
            };
        }

        public async Task<TokenResponseDto> LoginAsync(LoginRequestDto dto)
        {
            _logger.LogInformation("Вход пользователя {Email}", dto.Email);
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                throw new UnauthorizedAccessException("Неверный email или пароль");

            var passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!passwordValid)
                throw new UnauthorizedAccessException("Неверный email или пароль");

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "User";
            var token = _tokenGenerator.GenerateToken(user.Id, user.Email!, role, user.FullName);

            return new TokenResponseDto
            {
                Token = token,
                Expiration = DateTime.UtcNow.AddMinutes(60)
            };
        }
    }
}