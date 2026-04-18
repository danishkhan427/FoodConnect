using FoodConnect.Domain.Entities;

namespace FoodConnect.Application.Interfaces.Repositories;

public interface IDishRepository : IRepository<Dish>
{
    Task<IEnumerable<Dish>> GetByRestaurantIdAsync(int restaurantId);
    Task<IEnumerable<Dish>> GetAvailableDishesAsync();
    Task<IEnumerable<Dish>> GetAvailableDishesByRestaurantIdAsync(int restaurantId);
    Task<Dish?> GetWithReviewsAsync(int id);
    Task<bool> UpdateStatusAsync(int id, Shared.Models.DishStatus status);
    Task<bool> DeleteDishWithRelatedDataAsync(int dishId);
    Task<IEnumerable<Dish>> SearchAvailableAsync(string? query, string? category, int? restaurantId, decimal? minPrice, decimal? maxPrice);
}

