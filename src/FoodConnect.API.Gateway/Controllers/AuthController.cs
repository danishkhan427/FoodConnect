using FoodConnect.Application.Interfaces;
using FoodConnect.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace FoodConnect.API.Gateway.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login([FromBody] LoginRequest request)
    {
        if (request == null || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
        {
            return BadRequest(new ApiResponse<LoginResponse>
            {
                Success = false,
                Message = "Email and password are required"
            });
        }

        var result = await _authService.LoginAsync(request);
        if (result == null)
        {
            // Check if it's a restaurant with pending/rejected status
            var userRepo = HttpContext.RequestServices.GetRequiredService<FoodConnect.Application.Interfaces.Repositories.IUserRepository>();
            var restaurantRepo = HttpContext.RequestServices.GetRequiredService<FoodConnect.Application.Interfaces.Repositories.IRestaurantRepository>();
            
            var user = await userRepo.GetByEmailAsync(request.Email);
            if (user != null && user.Role == Shared.Models.UserRole.Restaurant)
            {
                var restaurant = await restaurantRepo.GetByUserIdAsync(user.Id);
                if (restaurant != null)
                {
                    if (restaurant.Status == Shared.Models.RestaurantStatus.Pending)
                    {
                        return BadRequest(new ApiResponse<LoginResponse>
                        {
                            Success = false,
                            Message = "Your restaurant enrollment is pending admin approval. Please wait for approval before logging in."
                        });
                    }
                    else if (restaurant.Status == Shared.Models.RestaurantStatus.Rejected)
                    {
                        return BadRequest(new ApiResponse<LoginResponse>
                        {
                            Success = false,
                            Message = "Your restaurant enrollment has been rejected. Please contact admin."
                        });
                    }
                }
            }
            
            return BadRequest(new ApiResponse<LoginResponse>
            {
                Success = false,
                Message = "Invalid email or password"
            });
        }

        return Ok(new ApiResponse<LoginResponse>
        {
            Success = true,
            Message = "Login successful",
            Data = result
        });
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Register([FromBody] RegisterRequest request)
    {
        if (!ModelState.IsValid)
        {
            var first = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault();
            return BadRequest(new ApiResponse<LoginResponse>
            {
                Success = false,
                Message = first ?? "Invalid registration data"
            });
        }

        var result = await _authService.RegisterAsync(request);
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<string>>> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        if (request == null || string.IsNullOrEmpty(request.Email))
        {
            return BadRequest(new ApiResponse<string>
            {
                Success = false,
                Message = "Email is required"
            });
        }

        var result = await _authService.ForgotPasswordAsync(request.Email);
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<bool>>> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        if (request == null || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Token) || string.IsNullOrEmpty(request.NewPassword))
        {
            return BadRequest(new ApiResponse<bool>
            {
                Success = false,
                Message = "Email, token, and new password are required"
            });
        }

        var result = await _authService.ResetPasswordAsync(request.Email, request.Token, request.NewPassword);
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}

