using FoodConnect.Shared.DTOs;

namespace FoodConnect.UI.Services;

public interface ICoinService
{
    Task<ApiResponse<decimal>?> GetMyCoinsAsync();
    Task<ApiResponse<decimal>?> GetTotalAdminCoinsAsync();
    Task<ApiResponse<bool>?> GetAdminCommissionStatusAsync();
    Task<ApiResponse<bool>?> SetAdminCommissionStatusAsync(bool isEnabled);
}

