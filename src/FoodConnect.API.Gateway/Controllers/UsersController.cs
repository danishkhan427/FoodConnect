using FoodConnect.Application.Interfaces.Repositories;
using FoodConnect.Shared.DTOs;
using FoodConnect.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FoodConnect.API.Gateway.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IReviewRepository _reviewRepository;
    private readonly ICoinRepository _coinRepository;

    public UsersController(
        IUserRepository userRepository,
        IOrderRepository orderRepository,
        IReviewRepository reviewRepository,
        ICoinRepository coinRepository)
    {
        _userRepository = userRepository;
        _orderRepository = orderRepository;
        _reviewRepository = reviewRepository;
        _coinRepository = coinRepository;
    }

    /// <summary>Single lightweight call for customer profile stats (coins, order totals, review count).</summary>
    [HttpGet("me/customer-stats")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<ApiResponse<CustomerProfileStatsDto>>> GetMyCustomerStats()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var customerId))
        {
            return Unauthorized(new ApiResponse<CustomerProfileStatsDto>
            {
                Success = false,
                Message = "Invalid user token"
            });
        }

        try
        {
            // Sequential awaits: repositories share one scoped DbContext; parallel Task.WhenAll would
            // run concurrent queries on the same context and throw.
            var user = await _userRepository.GetByIdAsync(customerId);
            var coinBalance = await _coinRepository.GetBalanceByUserIdAsync(customerId);
            var (orderCount, totalSpent) = await _orderRepository.GetCustomerOrderStatsAsync(customerId);
            var reviewCount = await _reviewRepository.CountByCustomerIdAsync(customerId);

            var dto = new CustomerProfileStatsDto
            {
                CoinBalance = coinBalance,
                OrderCount = orderCount,
                TotalSpent = totalSpent,
                ReviewCount = reviewCount,
                MemberSince = user?.CreatedAt ?? DateTime.UtcNow
            };

            return Ok(new ApiResponse<CustomerProfileStatsDto>
            {
                Success = true,
                Message = "OK",
                Data = dto
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<CustomerProfileStatsDto>
            {
                Success = false,
                Message = "Error loading profile stats",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpGet("customers")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> GetAllCustomers()
    {
        try
        {
            var customers = await _userRepository.GetCustomersWithDetailsAsync();
            
            var customerList = customers.Select(c => new
            {
                id = c.Id,
                name = c.Name,
                email = c.Email,
                createdAt = c.CreatedAt,
                registrationDate = c.CreatedAt,
                updatedAt = c.UpdatedAt,
                totalOrders = c.Orders?.Count ?? 0,
                totalReviews = c.Reviews?.Count ?? 0
            }).ToList();

            return Ok(new ApiResponse<IEnumerable<object>>
            {
                Success = true,
                Message = "Customers retrieved successfully",
                Data = customerList
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<IEnumerable<object>>
            {
                Success = false,
                Message = "Error retrieving customers",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpGet("customers/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> GetCustomerById(int id)
    {
        try
        {
            var customer = await _userRepository.GetCustomerWithFullDetailsAsync(id);
            
            if (customer == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Customer not found"
                });
            }

            var ordersList = customer.Orders?.Select(o => new
            {
                id = o.Id,
                totalAmount = o.TotalAmount,
                status = o.Status,
                createdAt = o.CreatedAt,
                restaurantName = o.Restaurant?.Name ?? "Unknown"
            }).ToList<object>() ?? new List<object>();

            var reviewsList = customer.Reviews?.Select(r => new
            {
                id = r.Id,
                rating = r.Rating,
                comment = r.Comment,
                createdAt = r.CreatedAt,
                dishName = r.Dish?.Name ?? "Unknown"
            }).ToList<object>() ?? new List<object>();

            var customerData = new
            {
                id = customer.Id,
                name = customer.Name,
                email = customer.Email,
                createdAt = customer.CreatedAt,
                updatedAt = customer.UpdatedAt,
                totalOrders = customer.Orders?.Count ?? 0,
                totalReviews = customer.Reviews?.Count ?? 0,
                coinBalance = customer.Coin?.Balance ?? 0,
                orders = ordersList,
                reviews = reviewsList
            };

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Customer details retrieved successfully",
                Data = customerData
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<object>
            {
                Success = false,
                Message = "Error retrieving customer details",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpDelete("customers/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteCustomer(int id)
    {
        try
        {
            var customer = await _userRepository.GetCustomerWithFullDetailsAsync(id);
            
            if (customer == null)
            {
                return NotFound(new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Customer not found"
                });
            }

            // Delete related reviews first
            var reviews = await _reviewRepository.GetByCustomerIdAsync(customer.Id);
            foreach (var review in reviews)
            {
                await _reviewRepository.DeleteAsync(review);
            }

            // Delete related orders (OrderItems will cascade)
            var orders = await _orderRepository.GetByCustomerIdAsync(customer.Id);
            foreach (var order in orders)
            {
                await _orderRepository.DeleteAsync(order);
            }

            // Delete customer's coin if exists
            if (customer.Coin != null)
            {
                await _userRepository.DeleteCoinAsync(customer.Coin.Id);
            }

            // Delete the customer
            await _userRepository.DeleteAsync(customer);

            return Ok(new ApiResponse<bool>
            {
                Success = true,
                Message = "Customer deleted successfully",
                Data = true
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<bool>
            {
                Success = false,
                Message = $"Error deleting customer: {ex.Message}",
                Data = false
            });
        }
    }
}

