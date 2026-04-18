using FoodConnect.Domain.Entities;
using FoodConnect.Shared.DTOs;
using FoodConnect.Shared.Models;

namespace FoodConnect.Application.Interfaces;

public interface IRestaurantService
{
    Task<ApiResponse<Restaurant>> CreateRestaurantRequestAsync(int userId, string restaurantName, string email);
    Task<ApiResponse<bool>> ApproveRestaurantAsync(int restaurantId);
    Task<ApiResponse<bool>> RejectRestaurantAsync(int restaurantId);
    Task<ApiResponse<Restaurant>> UpdateRestaurantAsync(int restaurantId, UpdateRestaurantRequest request);
    Task<ApiResponse<IEnumerable<Restaurant>>> GetPendingRestaurantsAsync();
    Task<ApiResponse<IEnumerable<Restaurant>>> GetAllRestaurantsAsync();
    Task<ApiResponse<IEnumerable<Restaurant>>> GetApprovedRestaurantsAsync();
    Task<ApiResponse<Restaurant?>> GetRestaurantByUserIdAsync(int userId);
    Task<ApiResponse<Restaurant?>> GetRestaurantByIdAsync(int restaurantId);
    Task<ApiResponse<IEnumerable<Restaurant>>> SearchRestaurantsAsync(string? query, RestaurantStatus? status);
    Task<ApiResponse<bool>> DeleteRestaurantAsync(int restaurantId);
}

