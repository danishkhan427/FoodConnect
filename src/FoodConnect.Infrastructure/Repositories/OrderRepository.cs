using FoodConnect.Application.Interfaces.Repositories;
using FoodConnect.Domain.Entities;
using FoodConnect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace FoodConnect.Infrastructure.Repositories;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(FoodConnectDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Order>> GetByCustomerIdAsync(int customerId)
    {
        return await _dbSet
            .Include(o => o.Restaurant)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Dish)
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<object>> GetByCustomerIdListedAsync(int customerId)
    {
        var rows = await _dbSet
            .AsNoTracking()
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new
            {
                id = o.Id,
                restaurantId = o.RestaurantId,
                totalAmount = o.TotalAmount,
                status = (int)o.Status,
                createdAt = o.CreatedAt,
                fullName = o.FullName,
                address = o.Address,
                phone = o.Phone,
                specialInstructions = o.SpecialInstructions,
                restaurant = new { id = o.Restaurant.Id, name = o.Restaurant.Name },
                orderItems = o.OrderItems.Select(oi => new
                {
                    dishId = oi.DishId,
                    quantity = oi.Quantity,
                    price = oi.Price,
                    dish = new
                    {
                        id = oi.Dish.Id,
                        name = oi.Dish.Name,
                        price = oi.Dish.Price,
                        discountPercentage = oi.Dish.DiscountPercentage,
                        imagePath = oi.Dish.ImagePath,
                        promoCode = oi.Dish.PromoCode,
                        promoDiscountPercentage = oi.Dish.PromoDiscountPercentage
                    }
                }).ToList()
            })
            .ToListAsync();

        return rows.Select(r => (object)r).ToList();
    }

    public async Task<IEnumerable<Order>> GetByRestaurantIdAsync(int restaurantId)
    {
        return await _dbSet
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Dish)
            .Where(o => o.RestaurantId == restaurantId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<object>> GetByRestaurantIdListedAsync(int restaurantId)
    {
        var rows = await _dbSet
            .AsNoTracking()
            .Where(o => o.RestaurantId == restaurantId)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new
            {
                id = o.Id,
                totalAmount = o.TotalAmount,
                status = (int)o.Status,
                createdAt = o.CreatedAt,
                fullName = o.FullName,
                address = o.Address,
                phone = o.Phone,
                specialInstructions = o.SpecialInstructions,
                orderItems = o.OrderItems.Select(oi => new
                {
                    dishId = oi.DishId,
                    quantity = oi.Quantity,
                    price = oi.Price,
                    dish = new { id = oi.Dish.Id, name = oi.Dish.Name }
                }).ToList()
            })
            .ToListAsync();

        return rows.Select(r => (object)r).ToList();
    }

    public async Task<int> CountByRestaurantIdAsync(int restaurantId)
    {
        return await _dbSet.CountAsync(o => o.RestaurantId == restaurantId);
    }

    public async Task<(int OrderCount, decimal TotalSpent)> GetCustomerOrderStatsAsync(int customerId)
    {
        var orderCount = await _dbSet.AsNoTracking().CountAsync(o => o.CustomerId == customerId);
        if (orderCount == 0)
            return (0, 0m);
        var totalSpent = await _dbSet.AsNoTracking()
            .Where(o => o.CustomerId == customerId)
            .SumAsync(o => o.TotalAmount);
        return (orderCount, totalSpent);
    }

    public async Task<Order?> GetWithItemsAsync(int id)
    {
        return await _dbSet
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Dish)
            .Include(o => o.Customer)
            .Include(o => o.Restaurant)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public new async Task<IEnumerable<object>> GetAllAsync()
    {
        return await _dbSet
            .Include(o => o.Customer)
            .Include(o => o.Restaurant)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new
            {
                id = o.Id,
                totalAmount = o.TotalAmount,
                status = (int)o.Status,
                createdAt = o.CreatedAt,
                customer = new
                {
                    name = o.Customer.Name
                },
                restaurant = new
                {
                    name = o.Restaurant.Name
                }
            })
            .ToListAsync<object>();
    }
}

