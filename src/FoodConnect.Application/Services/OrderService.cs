using FoodConnect.Application.Interfaces;
using FoodConnect.Application.Interfaces.Repositories;
using FoodConnect.Domain.Entities;
using FoodConnect.Shared.Constants;
using FoodConnect.Shared.DTOs;
using FoodConnect.Shared.Models;

namespace FoodConnect.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly IDishRepository _dishRepository;
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly ICoinRepository _coinRepository;
    private readonly IUserRepository _userRepository;
    private readonly INotificationService _notificationService;

    public OrderService(
        IOrderRepository orderRepository,
        IOrderItemRepository orderItemRepository,
        IDishRepository dishRepository,
        IRestaurantRepository restaurantRepository,
        ICoinRepository coinRepository,
        IUserRepository userRepository,
        INotificationService notificationService)
    {
        _orderRepository = orderRepository;
        _orderItemRepository = orderItemRepository;
        _dishRepository = dishRepository;
        _restaurantRepository = restaurantRepository;
        _coinRepository = coinRepository;
        _userRepository = userRepository;
        _notificationService = notificationService;
    }

    public async Task<ApiResponse<Order>> CreateOrderAsync(int customerId, int restaurantId, List<OrderItemDto> items, string fullName, string address, string phone, string? specialInstructions = null, string? promoCode = null)
    {
        var response = new ApiResponse<Order>();
        try
        {
            var restaurant = await _restaurantRepository.GetByIdAsync(restaurantId);
            if (restaurant == null || restaurant.Status != RestaurantStatus.Approved)
            {
                response.Success = false;
                response.Message = "Restaurant not found or not approved";
                return response;
            }

            decimal totalAmount = 0;
            var orderItems = new List<OrderItem>();

            foreach (var item in items)
            {
                var dish = await _dishRepository.GetByIdAsync(item.DishId);
                if (dish == null)
                {
                    response.Success = false;
                    response.Message = $"Dish (ID: {item.DishId}) not found. It may have been removed.";
                    return response;
                }
                
                if (dish.RestaurantId != restaurantId)
                {
                    response.Success = false;
                    response.Message = $"Dish '{dish.Name}' (ID: {item.DishId}) does not belong to this restaurant.";
                    return response;
                }
                
                if (dish.Status != DishStatus.Available)
                {
                    response.Success = false;
                    var statusText = dish.Status == DishStatus.Unavailable ? "unavailable" : dish.Status.ToString().ToLower();
                    response.Message = $"Dish '{dish.Name}' (ID: {item.DishId}) is currently {statusText}. Please remove it from your cart.";
                    return response;
                }

                // Match Checkout.razor / CartItem: dish discount first, then promo % on that reduced unit price.
                var unitPrice = dish.Price;
                if (dish.DiscountPercentage.HasValue && dish.DiscountPercentage.Value > 0)
                {
                    var discount = dish.DiscountPercentage.Value;
                    if (discount < 0) discount = 0;
                    if (discount > 100) discount = 100;

                    var multiplier = 1m - (discount / 100m);
                    unitPrice = Math.Round(dish.Price * multiplier, 2, MidpointRounding.AwayFromZero);
                }

                var normalizedPromo = string.IsNullOrWhiteSpace(promoCode) ? null : promoCode.Trim().ToUpperInvariant();
                if (!string.IsNullOrEmpty(normalizedPromo) &&
                    !string.IsNullOrWhiteSpace(dish.PromoCode) &&
                    string.Equals(dish.PromoCode.Trim(), normalizedPromo, StringComparison.OrdinalIgnoreCase) &&
                    dish.PromoDiscountPercentage.HasValue &&
                    dish.PromoDiscountPercentage.Value > 0)
                {
                    var promoPct = dish.PromoDiscountPercentage.Value;
                    if (promoPct < 0) promoPct = 0;
                    if (promoPct > 100) promoPct = 100;
                    unitPrice = Math.Round(unitPrice * (1m - promoPct / 100m), 2, MidpointRounding.AwayFromZero);
                }

                var orderItem = new OrderItem
                {
                    DishId = item.DishId,
                    Quantity = item.Quantity,
                    // Store the final unit price actually charged (after discount if applicable).
                    Price = unitPrice
                };

                totalAmount += unitPrice * item.Quantity;
                orderItems.Add(orderItem);
            }

            var order = new Order
            {
                CustomerId = customerId,
                RestaurantId = restaurantId,
                TotalAmount = totalAmount,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                FullName = fullName,
                Address = address,
                Phone = phone,
                SpecialInstructions = specialInstructions
            };

            order = await _orderRepository.AddAsync(order);

            // Add order items
            foreach (var item in orderItems)
            {
                item.OrderId = order.Id;
                await _orderItemRepository.AddAsync(item);
            }

            // Note: Coins are only added when order status is changed to "Delivered" in UpdateOrderStatusAsync

            // Notify restaurant
            await _notificationService.CreateNotificationAsync(
                restaurant.UserId,
                "New Order",
                $"You have received a new order of ${totalAmount:F2}"
            );

            response.Success = true;
            response.Message = "Order created successfully";
            response.Data = order;

            return response;
        }
        catch (Exception ex)
        {
            response.Success = false;
            var errorMessage = ex.InnerException?.Message ?? ex.Message;
            response.Message = $"Error creating order: {errorMessage}";
            response.Errors.Add(ex.ToString());
            
            // Check if it's a database column error (migration not run)
            if (errorMessage.Contains("Invalid column name") || 
                errorMessage.Contains("FullName") || 
                errorMessage.Contains("Address") || 
                errorMessage.Contains("Phone") ||
                errorMessage.Contains("Column") ||
                errorMessage.Contains("does not exist"))
            {
                response.Message = "Database migration required. The Order table is missing required columns. Please run: dotnet ef migrations add AddOrderCustomerInfo --project ../FoodConnect.Infrastructure --startup-project . && dotnet ef database update --project ../FoodConnect.Infrastructure --startup-project .";
            }
            
            return response;
        }
    }

    public async Task<ApiResponse<IEnumerable<object>>> GetCustomerOrdersAsync(int customerId)
    {
        var orders = await _orderRepository.GetByCustomerIdListedAsync(customerId);
        return new ApiResponse<IEnumerable<object>>
        {
            Success = true,
            Data = orders
        };
    }

    public async Task<ApiResponse<IEnumerable<object>>> GetRestaurantOrdersAsync(int restaurantId)
    {
        var orders = await _orderRepository.GetByRestaurantIdListedAsync(restaurantId);
        return new ApiResponse<IEnumerable<object>>
        {
            Success = true,
            Data = orders
        };
    }

    public async Task<ApiResponse<int>> GetRestaurantOrderCountAsync(int restaurantId)
    {
        var count = await _orderRepository.CountByRestaurantIdAsync(restaurantId);
        return new ApiResponse<int>
        {
            Success = true,
            Data = count
        };
    }

    public async Task<ApiResponse<Order?>> GetOrderByIdAsync(int orderId)
    {
        var order = await _orderRepository.GetWithItemsAsync(orderId);
        return new ApiResponse<Order?>
        {
            Success = true,
            Data = order
        };
    }

    public async Task<ApiResponse<bool>> UpdateOrderStatusAsync(int orderId, OrderStatus status)
    {
        var response = new ApiResponse<bool>();

        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null)
        {
            response.Success = false;
            response.Message = "Order not found";
            return response;
        }

        var previousStatus = order.Status;
        order.Status = status;
        order.UpdatedAt = DateTime.UtcNow;
        await _orderRepository.UpdateAsync(order);

        // Add coins only when order is marked as Delivered (and wasn't already Delivered)
        if (status == OrderStatus.Delivered && previousStatus != OrderStatus.Delivered)
        {
            var restaurant = await _restaurantRepository.GetByIdAsync(order.RestaurantId);
            if (restaurant != null)
            {
                // Calculate coins - Admin gets 30%, Restaurant gets 70%
                var adminCoins = order.TotalAmount * AppConstants.AdminCommissionPercentage;
                var restaurantCoins = order.TotalAmount * AppConstants.RestaurantPercentage;

                // Update admin coins
                var adminUsers = await _userRepository.FindAsync(u => u.Role == UserRole.Admin);
                foreach (var admin in adminUsers)
                {
                    var adminCoin = await _coinRepository.GetByUserIdAsync(admin.Id);
                    if (adminCoin != null)
                    {
                        adminCoin.Balance += adminCoins;
                        adminCoin.UpdatedAt = DateTime.UtcNow;
                        await _coinRepository.UpdateAsync(adminCoin);
                    }
                }

                // Update restaurant coins
                var restaurantCoin = await _coinRepository.GetByUserIdAsync(restaurant.UserId);
                if (restaurantCoin != null)
                {
                    restaurantCoin.Balance += restaurantCoins;
                    restaurantCoin.UpdatedAt = DateTime.UtcNow;
                    await _coinRepository.UpdateAsync(restaurantCoin);
                }

                // Notify restaurant about coins earned
                await _notificationService.CreateNotificationAsync(
                    restaurant.UserId,
                    "Order Completed - Coins Added",
                    $"Order #{orderId} has been completed. You earned ${restaurantCoins:F2} coins (70% of ${order.TotalAmount:F2})"
                );
            }
        }

        // Notify customer
        await _notificationService.CreateNotificationAsync(
            order.CustomerId,
            "Order Status Updated",
            $"Your order #{orderId} status has been updated to {status}"
        );

        response.Success = true;
        response.Message = "Order status updated";
        response.Data = true;

        return response;
    }

    public async Task<ApiResponse<IEnumerable<object>>> GetAllOrdersAsync()
    {
        var orders = await _orderRepository.GetAllAsync();
        return new ApiResponse<IEnumerable<object>>
        {
            Success = true,
            Data = orders
        };
    }
}

