using FoodConnect.Domain.Entities;
using FoodConnect.Shared.DTOs;

namespace FoodConnect.Application.Interfaces;

public interface IDishService
{
    Task<ApiResponse<Dish>> CreateDishAsync(int restaurantId, string name, string description, decimal price, decimal? discountPercentage, string category, string? imagePath, string? promoCode, decimal? promoDiscountPercentage);
    Task<ApiResponse<Dish>> UpdateDishAsync(int dishId, int restaurantId, string? name, string? description, decimal? price, decimal? discountPercentage, string? category, string? imagePath, string? promoCode, decimal? promoDiscountPercentage);
    Task<ApiResponse<bool>> DeleteDishAsync(int dishId, int restaurantId);
    Task<ApiResponse<IEnumerable<Dish>>> GetDishesByRestaurantAsync(int restaurantId);
    Task<ApiResponse<IEnumerable<Dish>>> GetAvailableDishesAsync();
    Task<ApiResponse<IEnumerable<Dish>>> GetAvailableDishesByRestaurantAsync(int restaurantId);
    Task<ApiResponse<Dish?>> GetDishByIdAsync(int dishId);
    Task<ApiResponse<IEnumerable<Dish>>> SearchAvailableDishesAsync(string? query, string? category, int? restaurantId, decimal? minPrice, decimal? maxPrice);
}

