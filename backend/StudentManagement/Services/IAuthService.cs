using StudentManagement.DTOs.Auth;

namespace StudentManagement.Services;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task<RegisterResponse> RegisterAsync(RegisterRequest request);
    CaptchaResponse GetCaptcha();
}
