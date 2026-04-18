using FoodConnect.Domain.Entities;

namespace FoodConnect.Application.Interfaces.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<IReadOnlyList<int>> GetUserIdsByRoleAsync(FoodConnect.Shared.Models.UserRole role);
    Task<User?> GetWithRestaurantAsync(int id);
    Task<IEnumerable<User>> GetCustomersWithDetailsAsync();
    Task<User?> GetCustomerWithFullDetailsAsync(int id);
    Task DeleteCoinAsync(int coinId);
}

