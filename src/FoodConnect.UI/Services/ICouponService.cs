using FoodConnect.Shared.DTOs;

namespace FoodConnect.UI.Services;

public interface ICouponService
{
    Task<ApiResponse<CouponValidateResult>?> ValidateAsync(string code, int restaurantId, decimal cartTotal);
}

