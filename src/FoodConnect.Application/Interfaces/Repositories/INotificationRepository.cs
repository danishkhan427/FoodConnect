using FoodConnect.Domain.Entities;

namespace FoodConnect.Application.Interfaces.Repositories;

public interface INotificationRepository : IRepository<Notification>
{
    Task<IEnumerable<Notification>> GetByUserIdAsync(int userId);
    Task<int> GetUnreadCountAsync(int userId);
    Task AddRangeAsync(IEnumerable<Notification> notifications);
}

