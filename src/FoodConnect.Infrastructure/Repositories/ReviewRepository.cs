using FoodConnect.Application.Interfaces.Repositories;
using FoodConnect.Domain.Entities;
using FoodConnect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FoodConnect.Infrastructure.Repositories;

public class ReviewRepository : Repository<Review>, IReviewRepository
{
    public ReviewRepository(FoodConnectDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Review>> GetByDishIdAsync(int dishId)
    {
        return await _dbSet
            .Include(r => r.Customer)
            .Where(r => r.DishId == dishId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Review>> GetByCustomerIdAsync(int customerId)
    {
        return await _dbSet
            .Include(r => r.Dish)
            .ThenInclude(d => d.Restaurant)
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<int> CountByCustomerIdAsync(int customerId)
    {
        return await _dbSet.AsNoTracking().CountAsync(r => r.CustomerId == customerId);
    }

    public new async Task<IEnumerable<Review>> GetAllAsync()
    {
        return await _dbSet
            .Include(r => r.Customer)
            .Include(r => r.Dish)
            .ThenInclude(d => d.Restaurant)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<(double averageRating, int reviewCount)> GetDishRatingSummaryAsync(int dishId)
    {
        var query = _dbSet.Where(r => r.DishId == dishId);
        var count = await query.CountAsync();
        if (count == 0)
        {
            return (0, 0);
        }

        var avg = await query.AverageAsync(r => (double)r.Rating);
        return (avg, count);
    }

    public async Task<(double averageRating, int reviewCount)> GetRestaurantRatingSummaryAsync(int restaurantId)
    {
        var query = _dbSet
            .Include(r => r.Dish)
            .Where(r => r.Dish.RestaurantId == restaurantId);

        var count = await query.CountAsync();
        if (count == 0)
        {
            return (0, 0);
        }

        var avg = await query.AverageAsync(r => (double)r.Rating);
        return (avg, count);
    }
}

