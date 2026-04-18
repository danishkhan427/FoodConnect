using FoodConnect.Shared.DTOs;

namespace FoodConnect.Application.Interfaces;

public interface ICoinService
{
    Task<ApiResponse<decimal>> GetUserCoinsAsync(int userId);
    Task<ApiResponse<decimal>> GetTotalAdminCoinsAsync();
    Task<ApiResponse<bool>> UpdateCoinsAsync(int userId, decimal amount);
}

