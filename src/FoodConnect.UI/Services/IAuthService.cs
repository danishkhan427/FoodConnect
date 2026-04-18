using FoodConnect.Shared.DTOs;

namespace FoodConnect.UI.Services;

public interface IAuthService
{
    event Action? AuthStateChanged;

    Task<ApiResponse<LoginResponse>?> LoginAsync(LoginRequest request);
    Task<ApiResponse<LoginResponse>?> RegisterAsync(RegisterRequest request);
    Task<ApiResponse<string>?> ForgotPasswordAsync(string email);
    Task<ApiResponse<bool>?> ResetPasswordAsync(string email, string token, string newPassword);
    string? GetToken();
    void SetToken(string token);
    void ClearToken();
    bool IsAuthenticated();
    string? GetUserRole();
    int? GetUserId();
    string? GetUserName();
    string? GetUserEmail();
}

