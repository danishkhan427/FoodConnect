using FoodConnect.Shared.DTOs;

namespace FoodConnect.UI.Services;

public interface IOrderService
{
    Task<ApiResponse<object>?> CreateOrderAsync(object order);
    Task<ApiResponse<object>?> GetMyOrdersAsync();
    Task<ApiResponse<object>?> GetRestaurantOrdersAsync();
    Task<ApiResponse<int>?> GetRestaurantOrdersCountAsync();
    Task<ApiResponse<object>?> GetRestaurantOrdersByIdAsync(int restaurantId);
    Task<ApiResponse<object>?> GetOrderByIdAsync(int id);
    Task<ApiResponse<bool>?> UpdateOrderStatusAsync(int id, object status);
    Task<ApiResponse<object>?> GetAllOrdersAsync();
}

