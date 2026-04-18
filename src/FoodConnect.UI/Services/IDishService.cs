using FoodConnect.Shared.DTOs;

namespace FoodConnect.UI.Services;

public interface IDishService
{
    Task<ApiResponse<object>?> GetDishesAsync(int? restaurantId = null);
    Task<ApiResponse<object>?> GetMyDishesAsync();
    Task<ApiResponse<object>?> GetDishByIdAsync(int id);
    Task<ApiResponse<object>?> CreateDishAsync(object dish);
    Task<ApiResponse<object>?> UpdateDishAsync(int id, object dish);
    Task<ApiResponse<bool>?> DeleteDishAsync(int id);
}

