using FoodConnect.Application.Interfaces;
using FoodConnect.Application.Interfaces.Repositories;
using FoodConnect.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FoodConnect.API.Gateway.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CoinsController : ControllerBase
{
    private readonly ICoinService _coinService;
    private readonly IAdminCommissionSettingRepository _adminCommissionSettingRepository;

    public CoinsController(ICoinService coinService, IAdminCommissionSettingRepository adminCommissionSettingRepository)
    {
        _coinService = coinService;
        _adminCommissionSettingRepository = adminCommissionSettingRepository;
    }

    [HttpGet("my-coins")]
    public async Task<ActionResult<ApiResponse<decimal>>> GetMyCoins()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _coinService.GetUserCoinsAsync(userId);
        return Ok(result);
    }

    [HttpGet("admin-total")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<decimal>>> GetTotalAdminCoins()
    {
        var result = await _coinService.GetTotalAdminCoinsAsync();
        return Ok(result);
    }

    [HttpGet("admin-commission-status")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<bool>>> GetAdminCommissionStatus()
    {
        var isEnabled = await _adminCommissionSettingRepository.IsEnabledAsync();
        return Ok(new ApiResponse<bool>
        {
            Success = true,
            Message = "Commission status fetched successfully",
            Data = isEnabled
        });
    }

    [HttpPut("admin-commission-status")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<bool>>> SetAdminCommissionStatus([FromBody] UpdateCommissionStatusRequest request)
    {
        var setting = await _adminCommissionSettingRepository.SetStatusAsync(request.IsEnabled);
        return Ok(new ApiResponse<bool>
        {
            Success = true,
            Message = setting.IsEnabled ? "Admin commission enabled" : "Admin commission disabled",
            Data = setting.IsEnabled
        });
    }
}

public class UpdateCommissionStatusRequest
{
    public bool IsEnabled { get; set; }
}

