using FoodConnect.Application.Interfaces.Repositories;
using FoodConnect.Domain.Entities;
using FoodConnect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace FoodConnect.Infrastructure.Repositories;

public class NotificationRepository : Repository<Notification>, INotificationRepository
{
    public NotificationRepository(FoodConnectDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Notification>> GetByUserIdAsync(int userId)
    {
        return await _dbSet
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task<int> GetUnreadCountAsync(int userId)
    {
        return await _dbSet
            .CountAsync(n => n.UserId == userId && !n.IsRead);
    }

    public async Task AddRangeAsync(IEnumerable<Notification> notifications)
    {
        var list = notifications.ToList();
        if (list.Count == 0)
        {
            return;
        }

        await _dbSet.AddRangeAsync(list);
        await _context.SaveChangesAsync();
    }
}

