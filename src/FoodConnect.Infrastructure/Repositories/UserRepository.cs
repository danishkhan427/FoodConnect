using FoodConnect.Application.Interfaces.Repositories;
using FoodConnect.Domain.Entities;
using FoodConnect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FoodConnect.Infrastructure.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(FoodConnectDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<IReadOnlyList<int>> GetUserIdsByRoleAsync(FoodConnect.Shared.Models.UserRole role)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(u => u.Role == role)
            .Select(u => u.Id)
            .ToListAsync();
    }

    public async Task<User?> GetWithRestaurantAsync(int id)
    {
        return await _dbSet
            .Include(u => u.Restaurant)
            .Include(u => u.Coin)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<IEnumerable<User>> GetCustomersWithDetailsAsync()
    {
        return await _dbSet
            .Include(u => u.Orders)
            .Include(u => u.Reviews)
            .Where(u => u.Role == FoodConnect.Shared.Models.UserRole.Customer)
            .ToListAsync();
    }

    public async Task<User?> GetCustomerWithFullDetailsAsync(int id)
    {
        return await _dbSet
            .Include(u => u.Orders)
                .ThenInclude(o => o.Restaurant)
            .Include(u => u.Reviews)
                .ThenInclude(r => r.Dish)
            .Include(u => u.Coin)
            .Where(u => u.Id == id && u.Role == FoodConnect.Shared.Models.UserRole.Customer)
            .FirstOrDefaultAsync();
    }

    public async Task DeleteCoinAsync(int coinId)
    {
        var coin = await _context.Set<FoodConnect.Domain.Entities.Coin>().FindAsync(coinId);
        if (coin != null)
        {
            _context.Set<FoodConnect.Domain.Entities.Coin>().Remove(coin);
            await _context.SaveChangesAsync();
        }
    }
}

