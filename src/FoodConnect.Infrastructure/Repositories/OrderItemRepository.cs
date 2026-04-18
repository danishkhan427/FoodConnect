using FoodConnect.Application.Interfaces.Repositories;
using FoodConnect.Domain.Entities;
using FoodConnect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FoodConnect.Infrastructure.Repositories;

public class OrderItemRepository : Repository<OrderItem>, IOrderItemRepository
{
    public OrderItemRepository(FoodConnectDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<OrderItem>> GetByOrderIdAsync(int orderId)
    {
        return await _dbSet
            .Include(oi => oi.Dish)
            .Where(oi => oi.OrderId == orderId)
            .ToListAsync();
    }

    public async Task<IEnumerable<OrderItem>> GetByDishIdAsync(int dishId)
    {
        return await _dbSet
            .Where(oi => oi.DishId == dishId)
            .ToListAsync();
    }
}

