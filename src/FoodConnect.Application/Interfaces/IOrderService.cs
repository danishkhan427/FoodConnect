using FoodConnect.Domain.Entities;
using FoodConnect.Shared.DTOs;

namespace FoodConnect.Application.Interfaces;

public interface IOrderService
{
    Task<ApiResponse<Order>> CreateOrderAsync(int customerId, int restaurantId, List<OrderItemDto> items, string fullName, string address, string phone, string? specialInstructions = null, string? promoCode = null);
    Task<ApiResponse<IEnumerable<object>>> GetCustomerOrdersAsync(int customerId);
    Task<ApiResponse<IEnumerable<object>>> GetRestaurantOrdersAsync(int restaurantId);
    Task<ApiResponse<int>> GetRestaurantOrderCountAsync(int restaurantId);
    Task<ApiResponse<Order?>> GetOrderByIdAsync(int orderId);
    Task<ApiResponse<bool>> UpdateOrderStatusAsync(int orderId, Shared.Models.OrderStatus status);
    Task<ApiResponse<IEnumerable<object>>> GetAllOrdersAsync();
}

public class OrderItemDto
{
    public int DishId { get; set; }
    public int Quantity { get; set; }
}

