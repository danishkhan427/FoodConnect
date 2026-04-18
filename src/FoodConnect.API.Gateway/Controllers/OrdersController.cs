using FoodConnect.Application.Interfaces;
using FoodConnect.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;

namespace FoodConnect.API.Gateway.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<ApiResponse<object>>> CreateOrder([FromBody] CreateOrderRequest request)
    {
        try
        {
            // Validate request
            if (request == null)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Request body is required"
                });
            }

            if (request.Items == null || !request.Items.Any())
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Order must contain at least one item"
                });
            }

            if (request.RestaurantId <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid restaurant ID"
                });
            }

            if (string.IsNullOrWhiteSpace(request.FullName))
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Full name is required"
                });
            }

            if (string.IsNullOrWhiteSpace(request.Address))
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Address is required"
                });
            }

            if (string.IsNullOrWhiteSpace(request.Phone))
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Phone number is required"
                });
            }

            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var customerId))
            {
                return Unauthorized(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid user token"
                });
            }
            var items = request.Items.Select(i => new OrderItemDto
            {
                DishId = i.DishId,
                Quantity = i.Quantity
            }).ToList();

            _logger.LogInformation("Creating order: CustomerId={CustomerId}, RestaurantId={RestaurantId}, ItemsCount={ItemsCount}, FullName={FullName}", 
                customerId, request.RestaurantId, items.Count, request.FullName);

            var result = await _orderService.CreateOrderAsync(
                customerId, 
                request.RestaurantId, 
                items,
                request.FullName ?? string.Empty,
                request.Address ?? string.Empty,
                request.Phone ?? string.Empty,
                request.SpecialInstructions,
                request.PromoCode
            );
            
            if (!result.Success)
            {
                _logger.LogWarning("Order creation failed: {Message}. Errors: {Errors}", 
                    result.Message, string.Join("; ", result.Errors));
                return BadRequest(result);
            }
            
            _logger.LogInformation("Order created successfully: OrderId={OrderId}", result.Data?.Id);
            
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating order for customer {CustomerId}", User.FindFirstValue(ClaimTypes.NameIdentifier));
            
            return StatusCode(500, new ApiResponse<object>
            {
                Success = false,
                Message = $"Internal server error: {ex.Message}",
                Errors = new List<string> { ex.InnerException?.Message ?? ex.Message }
            });
        }
    }

    [HttpGet("my-orders")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> GetMyOrders()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var customerId))
        {
            return Unauthorized(new ApiResponse<IEnumerable<object>>
            {
                Success = false,
                Message = "Invalid user token"
            });
        }
        var result = await _orderService.GetCustomerOrdersAsync(customerId);
        return Ok(result);
    }

    [HttpGet("restaurant-orders")]
    [Authorize(Roles = "Restaurant")]
    public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> GetRestaurantOrders()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized(new ApiResponse<IEnumerable<object>>
            {
                Success = false,
                Message = "Invalid user token"
            });
        }
        var restaurantService = HttpContext.RequestServices.GetRequiredService<IRestaurantService>();
        var restaurantResult = await restaurantService.GetRestaurantByUserIdAsync(userId);
        
        if (restaurantResult.Data == null)
        {
            return BadRequest(new ApiResponse<IEnumerable<object>>
            {
                Success = false,
                Message = "Restaurant not found"
            });
        }

        var result = await _orderService.GetRestaurantOrdersAsync(restaurantResult.Data.Id);
        return Ok(result);
    }

    [HttpGet("restaurant-orders/count")]
    [Authorize(Roles = "Restaurant")]
    public async Task<ActionResult<ApiResponse<int>>> GetRestaurantOrdersCount()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized(new ApiResponse<int>
            {
                Success = false,
                Message = "Invalid user token"
            });
        }

        var restaurantService = HttpContext.RequestServices.GetRequiredService<IRestaurantService>();
        var restaurantResult = await restaurantService.GetRestaurantByUserIdAsync(userId);
        if (!restaurantResult.Success || restaurantResult.Data == null)
        {
            return BadRequest(new ApiResponse<int>
            {
                Success = false,
                Message = "Restaurant not found"
            });
        }

        var result = await _orderService.GetRestaurantOrderCountAsync(restaurantResult.Data.Id);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> GetOrder(int id)
    {
        var result = await _orderService.GetOrderByIdAsync(id);
        if (!result.Success || result.Data == null)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Order not found"
            });
        }

        var role = User.FindFirstValue(ClaimTypes.Role);
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized(new ApiResponse<object>
            {
                Success = false,
                Message = "Invalid user token"
            });
        }

        if (string.Equals(role, "Customer", StringComparison.OrdinalIgnoreCase) && result.Data.CustomerId != userId)
        {
            return Forbid();
        }

        if (string.Equals(role, "Restaurant", StringComparison.OrdinalIgnoreCase))
        {
            var restaurantService = HttpContext.RequestServices.GetRequiredService<IRestaurantService>();
            var restaurantResult = await restaurantService.GetRestaurantByUserIdAsync(userId);
            if (!restaurantResult.Success || restaurantResult.Data == null || restaurantResult.Data.Id != result.Data.RestaurantId)
            {
                return Forbid();
            }
        }

        return Ok(result);
    }

    [HttpGet("restaurant/{restaurantId}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> GetRestaurantOrders(int restaurantId)
    {
        var result = await _orderService.GetRestaurantOrdersAsync(restaurantId);
        return Ok(result);
    }

    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> GetAllOrders()
    {
        var result = await _orderService.GetAllOrdersAsync();
        return Ok(result);
    }

    [HttpPut("{id}/status")]
    [Authorize(Roles = "Restaurant,Admin")]
    public async Task<ActionResult<ApiResponse<bool>>> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusRequest request)
    {
        var role = User.FindFirstValue(ClaimTypes.Role);
        if (string.Equals(role, "Restaurant", StringComparison.OrdinalIgnoreCase))
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            {
                return Unauthorized(new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Invalid user token"
                });
            }

            var restaurantService = HttpContext.RequestServices.GetRequiredService<IRestaurantService>();
            var restaurantResult = await restaurantService.GetRestaurantByUserIdAsync(userId);
            if (!restaurantResult.Success || restaurantResult.Data == null)
            {
                return Forbid();
            }

            var orderResult = await _orderService.GetOrderByIdAsync(id);
            if (!orderResult.Success || orderResult.Data == null || orderResult.Data.RestaurantId != restaurantResult.Data.Id)
            {
                return Forbid();
            }
        }

        var result = await _orderService.UpdateOrderStatusAsync(id, request.Status);
        return Ok(result);
    }
}

public class CreateOrderRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Restaurant ID must be valid.")]
    public int RestaurantId { get; set; }

    [MinLength(1, ErrorMessage = "Order must contain at least one item.")]
    public List<OrderItemRequest> Items { get; set; } = new();

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(120, ErrorMessage = "Full name cannot exceed 120 characters.")]
    public string? FullName { get; set; }

    [Required(ErrorMessage = "Address is required.")]
    [StringLength(300, ErrorMessage = "Address cannot exceed 300 characters.")]
    public string? Address { get; set; }

    [Required(ErrorMessage = "Phone number is required.")]
    [RegularExpression(@"^\+?[0-9]{10,15}$", ErrorMessage = "Phone number format is invalid.")]
    public string? Phone { get; set; }

    [StringLength(500, ErrorMessage = "Special instructions cannot exceed 500 characters.")]
    public string? SpecialInstructions { get; set; }

    [StringLength(50, ErrorMessage = "Promo code cannot exceed 50 characters.")]
    public string? PromoCode { get; set; }
}

public class OrderItemRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Dish ID must be valid.")]
    public int DishId { get; set; }

    [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100.")]
    public int Quantity { get; set; }
}

public class UpdateOrderStatusRequest
{
    public Shared.Models.OrderStatus Status { get; set; }
}

