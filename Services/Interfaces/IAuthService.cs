using ElectiveCourses.DTOs.Auth;

namespace ElectiveCourses.Services.Interfaces
{
    public interface IAuthService
    {
        Task<TokenResponseDto> RegisterAsync(RegisterRequestDto dto);
        Task<TokenResponseDto> LoginAsync(LoginRequestDto dto);
    }
}