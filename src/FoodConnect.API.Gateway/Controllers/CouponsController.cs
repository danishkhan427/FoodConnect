using FoodConnect.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodConnect.API.Gateway.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CouponsController : ControllerBase
{
    // For now we keep coupons in-memory for simplicity.
    // You can later move these to the database.
    private static readonly List<(string Code, decimal Percentage, int? RestaurantId, string Description)> _coupons =
    [
        ("WELCOME10", 10m, null, "10% off for your first order"),
        ("DIKHAN20", 20m, null, "Special 20% off in Dera Ismail Khan"),
        // Example of restaurant-specific coupon (RestaurantId = 1)
        ("REST1-15", 15m, 1, "15% off at this restaurant")
    ];

    [HttpPost("validate")]
    public ActionResult<ApiResponse<CouponValidateResult>> Validate([FromBody] CouponValidateRequest request)
    {
        var response = new ApiResponse<CouponValidateResult>();

        if (request == null || string.IsNullOrWhiteSpace(request.Code))
        {
            response.Success = false;
            response.Message = "Promo code is required.";
            return Ok(response);
        }

        if (request.CartTotal <= 0)
        {
            response.Success = false;
            response.Message = "Cart total must be greater than zero.";
            return Ok(response);
        }

        var normalizedCode = request.Code.Trim().ToUpperInvariant();

        var coupon = _coupons.FirstOrDefault(c =>
            string.Equals(c.Code, normalizedCode, StringComparison.OrdinalIgnoreCase) &&
            (c.RestaurantId == null || c.RestaurantId == request.RestaurantId));

        if (coupon == default)
        {
            response.Success = false;
            response.Message = "Invalid or unsupported promo code for this restaurant.";
            return Ok(response);
        }

        var percentage = coupon.Percentage;
        if (percentage < 0) percentage = 0;
        if (percentage > 100) percentage = 100;

        var discountAmount = Math.Round(request.CartTotal * (percentage / 100m), 2, MidpointRounding.AwayFromZero);

        response.Success = true;
        response.Message = "Promo code applied.";
        response.Data = new CouponValidateResult
        {
            Code = coupon.Code,
            DiscountPercentage = percentage,
            DiscountAmount = discountAmount,
            Description = coupon.Description
        };

        return Ok(response);
    }
}

