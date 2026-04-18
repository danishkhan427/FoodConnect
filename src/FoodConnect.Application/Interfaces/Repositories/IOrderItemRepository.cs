using FoodConnect.Domain.Entities;

namespace FoodConnect.Application.Interfaces.Repositories;

public interface IOrderItemRepository : IRepository<OrderItem>
{
    Task<IEnumerable<OrderItem>> GetByOrderIdAsync(int orderId);
    Task<IEnumerable<OrderItem>> GetByDishIdAsync(int dishId);
}

