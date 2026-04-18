using FoodConnect.Domain.Entities;

namespace FoodConnect.Application.Interfaces.Repositories;

public interface IOrderRepository : IRepository<Order>
{
    Task<IEnumerable<Order>> GetByCustomerIdAsync(int customerId);
    /// <summary>Customer order list with minimal columns (fast; no full entity graph).</summary>
    Task<IReadOnlyList<object>> GetByCustomerIdListedAsync(int customerId);
    Task<IEnumerable<Order>> GetByRestaurantIdAsync(int restaurantId);
    /// <summary>Minimal fields for restaurant/admin order lists (fast query, small payload).</summary>
    Task<IReadOnlyList<object>> GetByRestaurantIdListedAsync(int restaurantId);
    Task<int> CountByRestaurantIdAsync(int restaurantId);
    /// <summary>Fast aggregates for customer profile (no order lines loaded).</summary>
    Task<(int OrderCount, decimal TotalSpent)> GetCustomerOrderStatsAsync(int customerId);
    Task<Order?> GetWithItemsAsync(int id);
    new Task<IEnumerable<Order>> GetAllAsync();
}

