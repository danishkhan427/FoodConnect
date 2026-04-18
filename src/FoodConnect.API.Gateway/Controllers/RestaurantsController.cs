using FoodConnect.Application.Interfaces;
using FoodConnect.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Claims;

namespace FoodConnect.API.Gateway.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RestaurantsController : ControllerBase
{
    private readonly IRestaurantService _restaurantService;

    public RestaurantsController(IRestaurantService restaurantService)
    {
        _restaurantService = restaurantService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> GetRestaurants()
    {
        // Check if user is authenticated and is admin - if so, return all restaurants
        if (User.Identity?.IsAuthenticated == true && User.IsInRole("Admin"))
        {
            var result = await _restaurantService.GetAllRestaurantsAsync();
            return Ok(result);
        }
        else
        {
            // For customers and anonymous users, return only approved restaurants
            var result = await _restaurantService.GetApprovedRestaurantsAsync();
            return Ok(result);
        }
    }

    [HttpGet("search")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> SearchRestaurants(
        [FromQuery(Name = "q")] string? query,
        [FromQuery] int? status)
    {
        // Map optional status int to RestaurantStatus enum if provided and valid
        Shared.Models.RestaurantStatus? statusEnum = null;
        if (status.HasValue && Enum.IsDefined(typeof(Shared.Models.RestaurantStatus), status.Value))
        {
            statusEnum = (Shared.Models.RestaurantStatus)status.Value;
        }

        // For non-admins and anonymous users, only search approved restaurants
        if (!(User.Identity?.IsAuthenticated == true && User.IsInRole("Admin")))
        {
            statusEnum = Shared.Models.RestaurantStatus.Approved;
        }

        var result = await _restaurantService.SearchRestaurantsAsync(query, statusEnum);
        return Ok(result);
    }

    [HttpGet("pending")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> GetPendingRestaurants()
    {
        var result = await _restaurantService.GetPendingRestaurantsAsync();
        return Ok(result);
    }

    [HttpGet("my-restaurant")]
    [Authorize(Roles = "Restaurant")]
    public async Task<ActionResult<ApiResponse<object>>> GetMyRestaurant()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _restaurantService.GetRestaurantByUserIdAsync(userId);
        return Ok(result);
    }

    [HttpPost("{id}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<bool>>> ApproveRestaurant(int id)
    {
        var result = await _restaurantService.ApproveRestaurantAsync(id);
        return Ok(result);
    }

    [HttpPost("{id}/reject")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<bool>>> RejectRestaurant(int id)
    {
        var result = await _restaurantService.RejectRestaurantAsync(id);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> GetRestaurantById(int id)
    {
        var result = await _restaurantService.GetRestaurantByIdAsync(id);
        return Ok(result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateRestaurant(int id, [FromBody] UpdateRestaurantRequest request)
    {
        if (request == null)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Request body is required"
            });
        }

        if (!ModelState.IsValid)
        {
            var first = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault();
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = first ?? "Invalid restaurant data"
            });
        }

        var result = await _restaurantService.UpdateRestaurantAsync(id, request);
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteRestaurant(int id)
    {
        var result = await _restaurantService.DeleteRestaurantAsync(id);
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}

