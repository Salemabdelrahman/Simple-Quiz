using SimpleQuiz.Application.Features.Auth.DTOs;

namespace SimpleQuiz.Application.Features.Auth.Interfaces {
    public interface IAuthService {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
        Task<UserProfileDto> GetProfileAsync(string userId);
        Task UpdateProfileAsync(string userId, UpdateProfileDto dto);
        Task ChangePasswordAsync(string userId, ChangePasswordDto dto);
    }
}