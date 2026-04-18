using FoodConnect.Domain.Entities;
using FoodConnect.Shared.Models;

namespace FoodConnect.Application.Interfaces.Repositories;

public interface IRestaurantRepository : IRepository<Restaurant>
{
    Task<IEnumerable<Restaurant>> GetByStatusAsync(RestaurantStatus status);
    Task<Restaurant?> GetWithDishesAsync(int id);
    Task<Restaurant?> GetByUserIdAsync(int userId);
    Task<IEnumerable<Restaurant>> SearchAsync(string? query, RestaurantStatus? status);
}

