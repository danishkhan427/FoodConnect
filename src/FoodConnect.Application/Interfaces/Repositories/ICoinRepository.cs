using FoodConnect.Domain.Entities;

namespace FoodConnect.Application.Interfaces.Repositories;

public interface ICoinRepository : IRepository<Coin>
{
    Task<Coin?> GetByUserIdAsync(int userId);
    /// <summary>Balance only; 0 if no coin row.</summary>
    Task<decimal> GetBalanceByUserIdAsync(int userId);
    Task<decimal> GetTotalAdminCoinsAsync();
    /// <summary>Apply multiple balance deltas in a single SaveChanges (faster than per-user updates).</summary>
    Task IncrementBalancesAsync(IReadOnlyDictionary<int, decimal> deltasByUserId);
}

