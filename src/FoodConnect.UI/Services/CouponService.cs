using FoodConnect.Shared.DTOs;
using System.Net.Http.Json;

namespace FoodConnect.UI.Services;

public class CouponService(HttpClient httpClient) : ICouponService
{
    private readonly HttpClient _httpClient = httpClient;

    public async Task<ApiResponse<CouponValidateResult>?> ValidateAsync(string code, int restaurantId, decimal cartTotal)
    {
        try
        {
            var request = new CouponValidateRequest
            {
                Code = code,
                RestaurantId = restaurantId,
                CartTotal = cartTotal
            };

            var response = await _httpClient.PostAsJsonAsync("api/coupons/validate", request);
            return await response.Content.ReadFromJsonAsync<ApiResponse<CouponValidateResult>>();
        }
        catch
        {
            return new ApiResponse<CouponValidateResult>
            {
                Success = false,
                Message = "Unable to validate promo code at the moment."
            };
        }
    }
}

