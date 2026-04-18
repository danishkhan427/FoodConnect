using FoodConnect.Shared.DTOs;

namespace FoodConnect.UI.Services;

public interface IRestaurantService
{
    Task<ApiResponse<object>?> GetRestaurantsAsync();
    Task<ApiResponse<object>?> GetPendingRestaurantsAsync();
    Task<ApiResponse<object>?> GetMyRestaurantAsync();
    Task<ApiResponse<object>?> GetRestaurantByIdAsync(int id);
    Task<ApiResponse<bool>?> ApproveRestaurantAsync(int id);
    Task<ApiResponse<bool>?> RejectRestaurantAsync(int id);
    Task<ApiResponse<object>?> UpdateRestaurantAsync(int id, UpdateRestaurantRequest request);
    Task<ApiResponse<bool>?> DeleteRestaurantAsync(int id);
}

