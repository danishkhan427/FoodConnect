using FoodConnect.Application.Interfaces;
using FoodConnect.Application.Interfaces.Repositories;
using FoodConnect.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FoodConnect.API.Gateway.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DishesController : ControllerBase
{
    private readonly IDishService _dishService;
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly ILogger<DishesController> _logger;

    public DishesController(IDishService dishService, IRestaurantRepository restaurantRepository, ILogger<DishesController> logger)
    {
        _dishService = dishService;
        _restaurantRepository = restaurantRepository;
        _logger = logger;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> GetDishes([FromQuery] int? restaurantId)
    {
        if (restaurantId.HasValue)
        {
            // For customers (anonymous or non-restaurant users), only show available dishes
            // Restaurant owners will use the "my-dishes" endpoint to see all their dishes
            var result = await _dishService.GetAvailableDishesByRestaurantAsync(restaurantId.Value);
            return Ok(result);
        }

        var availableResult = await _dishService.GetAvailableDishesAsync();
        return Ok(availableResult);
    }

    [HttpGet("search")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> SearchDishes(
        [FromQuery(Name = "q")] string? query,
        [FromQuery] string? category,
        [FromQuery] int? restaurantId,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice)
    {
        var result = await _dishService.SearchAvailableDishesAsync(query, category, restaurantId, minPrice, maxPrice);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<object>>> GetDish(int id)
    {
        var result = await _dishService.GetDishByIdAsync(id);
        return Ok(result);
    }

    [HttpGet("my-dishes")]
    [Authorize(Roles = "Restaurant")]
    public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> GetMyDishes()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var restaurant = await _restaurantRepository.GetByUserIdAsync(userId);
        
        if (restaurant == null)
        {
            return BadRequest(new ApiResponse<IEnumerable<object>>
            {
                Success = false,
                Message = "Restaurant not found"
            });
        }

        var result = await _dishService.GetDishesByRestaurantAsync(restaurant.Id);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Restaurant")]
    public async Task<ActionResult<ApiResponse<object>>> CreateDish([FromBody] CreateDishRequest request)
    {
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var restaurant = await _restaurantRepository.GetByUserIdAsync(userId);
            
            if (restaurant == null)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Restaurant not found"
                });
            }

            // Convert decimal? discountPercentage to int? if needed
            int? discountPercentageInt = null;
            if (request.DiscountPercentage.HasValue)
            {
                discountPercentageInt = (int)Math.Round(request.DiscountPercentage.Value);
            }

            var result = await _dishService.CreateDishAsync(
                restaurant.Id,
                request.Name,
                request.Description,
                request.Price,
                request.DiscountPercentage,
                request.Category,
                request.ImagePath,
                request.PromoCode,
                request.PromoDiscountPercentage
            );

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating dish for user {UserId}", User.FindFirstValue(ClaimTypes.NameIdentifier));
            return StatusCode(500, new ApiResponse<object>
            {
                Success = false,
                Message = $"Internal server error: {ex.Message}",
                Errors = new List<string> { ex.ToString() }
            });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Restaurant")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateDish(int id, [FromBody] UpdateDishRequest request)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var restaurant = await _restaurantRepository.GetByUserIdAsync(userId);
        
        if (restaurant == null)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Restaurant not found"
            });
        }

        var result = await _dishService.UpdateDishAsync(
            id,
            restaurant.Id,
            request.Name,
            request.Description,
            request.Price,
            request.DiscountPercentage,
            request.Category,
            request.ImagePath,
            request.PromoCode,
            request.PromoDiscountPercentage
        );

        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Restaurant")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteDish(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var restaurant = await _restaurantRepository.GetByUserIdAsync(userId);
        
        if (restaurant == null)
        {
            return BadRequest(new ApiResponse<bool>
            {
                Success = false,
                Message = "Restaurant not found"
            });
        }

        var result = await _dishService.DeleteDishAsync(id, restaurant.Id);
        return Ok(result);
    }
}

public class CreateDishRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? DiscountPercentage { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public string? PromoCode { get; set; }
    public decimal? PromoDiscountPercentage { get; set; }
}

public class UpdateDishRequest
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public decimal? Price { get; set; }
    public decimal? DiscountPercentage { get; set; }
    public string? Category { get; set; }
    public string? ImagePath { get; set; }
    public string? PromoCode { get; set; }
    public decimal? PromoDiscountPercentage { get; set; }
}

