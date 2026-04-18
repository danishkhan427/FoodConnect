using FoodConnect.Application.Interfaces.Repositories;
using FoodConnect.Domain.Entities;
using FoodConnect.Infrastructure.Data;
using FoodConnect.Shared.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace FoodConnect.Infrastructure.Repositories;

public class CoinRepository : Repository<Coin>, ICoinRepository
{
    public CoinRepository(FoodConnectDbContext context) : base(context)
    {
    }

    public async Task<Coin?> GetByUserIdAsync(int userId)
    {
        return await _dbSet
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.UserId == userId);
    }

    public async Task<decimal> GetBalanceByUserIdAsync(int userId)
    {
        return await _dbSet.AsNoTracking()
            .Where(c => c.UserId == userId)
            .Select(c => c.Balance)
            .FirstOrDefaultAsync();
    }

    public async Task<decimal> GetTotalAdminCoinsAsync()
    {
        return await _dbSet
            .Include(c => c.User)
            .Where(c => c.User.Role == UserRole.Admin)
            .SumAsync(c => c.Balance);
    }

    public async Task IncrementBalancesAsync(IReadOnlyDictionary<int, decimal> deltasByUserId)
    {
        if (deltasByUserId == null || deltasByUserId.Count == 0)
        {
            return;
        }

        var userIds = deltasByUserId.Keys.ToList();
        var coins = await _dbSet.Where(c => userIds.Contains(c.UserId)).ToListAsync();
        var utc = DateTime.UtcNow;

        foreach (var kvp in deltasByUserId)
        {
            var coin = coins.FirstOrDefault(c => c.UserId == kvp.Key);
            if (coin == null || kvp.Value == 0m)
            {
                continue;
            }

            coin.Balance += kvp.Value;
            coin.UpdatedAt = utc;
        }

        await _context.SaveChangesAsync();
    }
}

