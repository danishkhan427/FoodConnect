using FoodConnect.Application.Interfaces.Repositories;
using FoodConnect.Domain.Entities;
using FoodConnect.Infrastructure.Data;
using FoodConnect.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodConnect.Infrastructure.Repositories;

public class RestaurantRepository : Repository<Restaurant>, IRestaurantRepository
{
    public RestaurantRepository(FoodConnectDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Restaurant>> GetByStatusAsync(RestaurantStatus status)
    {
        return await _dbSet
            .Include(r => r.User)
            .Where(r => r.Status == status)
            .ToListAsync();
    }

    public async Task<Restaurant?> GetWithDishesAsync(int id)
    {
        return await _dbSet
            .Include(r => r.Dishes)
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Restaurant?> GetByUserIdAsync(int userId)
    {
        return await _dbSet
            .Include(r => r.Dishes)
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.UserId == userId);
    }

    public override async Task<Restaurant?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<IEnumerable<Restaurant>> SearchAsync(string? query, RestaurantStatus? status)
    {
        var restaurants = _dbSet
            .Include(r => r.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query))
        {
            var q = query.Trim().ToLower();
            restaurants = restaurants.Where(r =>
                r.Name.ToLower().Contains(q) ||
                r.Address.ToLower().Contains(q) ||
                r.Email.ToLower().Contains(q) ||
                r.Phone.ToLower().Contains(q));
        }

        if (status.HasValue)
        {
            restaurants = restaurants.Where(r => r.Status == status.Value);
        }

        return await restaurants.ToListAsync();
    }
}

