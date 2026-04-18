using FoodConnect.Domain.Entities;

namespace FoodConnect.Application.Interfaces.Repositories;

public interface IReviewRepository : IRepository<Review>
{
    Task<IEnumerable<Review>> GetByDishIdAsync(int dishId);
    Task<IEnumerable<Review>> GetByCustomerIdAsync(int customerId);
    Task<int> CountByCustomerIdAsync(int customerId);
    Task<(double averageRating, int reviewCount)> GetDishRatingSummaryAsync(int dishId);
    Task<(double averageRating, int reviewCount)> GetRestaurantRatingSummaryAsync(int restaurantId);
}

