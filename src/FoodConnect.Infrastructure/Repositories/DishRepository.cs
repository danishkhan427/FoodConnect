using FoodConnect.Application.Interfaces.Repositories;
using FoodConnect.Domain.Entities;
using FoodConnect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FoodConnect.Infrastructure.Repositories;

public class DishRepository : Repository<Dish>, IDishRepository
{
    public DishRepository(FoodConnectDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Dish>> GetByRestaurantIdAsync(int restaurantId)
    {
        // Use AsNoTracking so dishes are not tracked in the DbContext.
        // This avoids EF trying to maintain the Restaurant-Dish relationship
        // when we later delete the restaurant after removing dishes via raw SQL.
        return await _dbSet
            .Include(d => d.Restaurant)
            .Where(d => d.RestaurantId == restaurantId)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<Dish>> GetAvailableDishesAsync()
    {
        return await _dbSet
            .Include(d => d.Restaurant)
            .Where(d => d.Status == Shared.Models.DishStatus.Available)
            .ToListAsync();
    }

    public async Task<IEnumerable<Dish>> GetAvailableDishesByRestaurantIdAsync(int restaurantId)
    {
        return await _dbSet
            .Include(d => d.Restaurant)
            .Where(d => d.RestaurantId == restaurantId && d.Status == Shared.Models.DishStatus.Available)
            .ToListAsync();
    }

    public async Task<Dish?> GetWithReviewsAsync(int id)
    {
        return await _dbSet
            .Include(d => d.Reviews)
            .ThenInclude(r => r.Customer)
            .Include(d => d.Restaurant)
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public override async Task<Dish?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(d => d.Restaurant)
            .FirstOrDefaultAsync(d => d.Id == id);
    }
    
    public async Task<bool> UpdateStatusAsync(int id, Shared.Models.DishStatus status)
    {
        // Direct SQL update to avoid EF Core tracking issues
        var rowsAffected = await _context.Database.ExecuteSqlRawAsync(
            "UPDATE Dishes SET Status = {0}, UpdatedAt = {1} WHERE Id = {2}",
            (int)status, DateTime.UtcNow, id);
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteDishWithRelatedDataAsync(int dishId)
    {
        // Use a transaction to ensure all deletions happen atomically
        using var transaction = await _context.Database.BeginTransactionAsync();
        
        try
        {
            // Delete all reviews for this dish first
            await _context.Database.ExecuteSqlRawAsync(
                "DELETE FROM Reviews WHERE DishId = {0}", dishId);

            // Delete all order items for this dish
            await _context.Database.ExecuteSqlRawAsync(
                "DELETE FROM OrderItems WHERE DishId = {0}", dishId);

            // Now delete the dish
            var rowsAffected = await _context.Database.ExecuteSqlRawAsync(
                "DELETE FROM Dishes WHERE Id = {0}", dishId);
            
            // Commit the transaction
            await transaction.CommitAsync();
            
            return rowsAffected > 0;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<IEnumerable<Dish>> SearchAvailableAsync(string? query, string? category, int? restaurantId, decimal? minPrice, decimal? maxPrice)
    {
        var dishes = _dbSet
            .Include(d => d.Restaurant)
            .Where(d => d.Status == Shared.Models.DishStatus.Available)
            .AsQueryable();

        if (restaurantId.HasValue)
        {
            dishes = dishes.Where(d => d.RestaurantId == restaurantId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query))
        {
            var q = query.Trim().ToLower();
            dishes = dishes.Where(d =>
                d.Name.ToLower().Contains(q) ||
                d.Description.ToLower().Contains(q) ||
                d.Category.ToLower().Contains(q));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var cat = category.Trim().ToLower();
            dishes = dishes.Where(d => d.Category.ToLower().Contains(cat));
        }

        if (minPrice.HasValue)
        {
            dishes = dishes.Where(d => d.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            dishes = dishes.Where(d => d.Price <= maxPrice.Value);
        }

        return await dishes.ToListAsync();
    }
}

