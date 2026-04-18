using FoodConnect.Application.Interfaces;
using FoodConnect.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FoodConnect.API.Gateway.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewsController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpGet("dish/{dishId}")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> GetReviewsByDish(int dishId)
    {
        var result = await _reviewService.GetReviewsByDishAsync(dishId);
        return Ok(result);
    }

    [HttpGet("dish/{dishId}/summary")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<RatingSummaryDto>>> GetDishRatingSummary(int dishId)
    {
        var result = await _reviewService.GetDishRatingSummaryAsync(dishId);
        return Ok(result);
    }

    [HttpGet("my-reviews")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> GetMyReviews()
    {
        var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _reviewService.GetReviewsByCustomerAsync(customerId);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<ApiResponse<object>>> CreateReview([FromBody] CreateReviewRequest request)
    {
        var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _reviewService.CreateReviewAsync(
            customerId,
            request.DishId,
            request.Rating,
            request.Comment
        );
        return Ok(result);
    }

    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> GetAllReviews()
    {
        var result = await _reviewService.GetAllReviewsAsync();
        if (!result.Success || result.Data == null)
        {
            return Ok(new ApiResponse<IEnumerable<object>>
            {
                Success = false,
                Message = result.Message,
                Errors = result.Errors,
                Data = Array.Empty<object>()
            });
        }

        // Project to a cycle-free shape for JSON serialization
        var projected = result.Data.Select(r => (object)new
        {
            id = r.Id,
            rating = r.Rating,
            comment = r.Comment,
            createdAt = r.CreatedAt,
            customer = new
            {
                id = r.CustomerId,
                name = r.Customer?.Name ?? "Unknown",
                email = r.Customer?.Email ?? "N/A"
            },
            dish = new
            {
                id = r.DishId,
                name = r.Dish?.Name ?? "Unknown",
                restaurant = new
                {
                    id = r.Dish?.RestaurantId ?? 0,
                    name = r.Dish?.Restaurant?.Name ?? "Unknown"
                }
            }
        }).ToList();

        return Ok(new ApiResponse<IEnumerable<object>>
        {
            Success = true,
            Message = "Reviews retrieved successfully",
            Data = projected
        });
    }

    [HttpGet("restaurant/{restaurantId}/summary")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<RatingSummaryDto>>> GetRestaurantRatingSummary(int restaurantId)
    {
        var result = await _reviewService.GetRestaurantRatingSummaryAsync(restaurantId);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteReview(int id)
    {
        var result = await _reviewService.DeleteReviewAsync(id);
        return Ok(result);
    }
}

public class CreateReviewRequest
{
    public int DishId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
}

