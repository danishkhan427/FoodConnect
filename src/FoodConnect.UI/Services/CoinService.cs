using FoodConnect.Shared.DTOs;
using System.Net.Http.Json;
using System.Net.Http.Headers;

namespace FoodConnect.UI.Services;

public class CoinService : ICoinService
{
    private readonly HttpClient _httpClient;
    private readonly IAuthService _authService;

    public CoinService(HttpClient httpClient, IAuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<ApiResponse<decimal>?> GetMyCoinsAsync()
    {
        try
        {
            var token = _authService.GetToken();
            if (string.IsNullOrEmpty(token))
            {
                return new ApiResponse<decimal>
                {
                    Success = false,
                    Message = "Not authenticated"
                };
            }

            if (_httpClient.DefaultRequestHeaders.Contains("Authorization"))
            {
                _httpClient.DefaultRequestHeaders.Remove("Authorization");
            }
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync("api/coins/my-coins");
            
            if (!response.IsSuccessStatusCode)
            {
                return new ApiResponse<decimal>
                {
                    Success = false,
                    Message = $"Failed to get coins: {response.StatusCode}"
                };
            }
            
            return await response.Content.ReadFromJsonAsync<ApiResponse<decimal>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<decimal>
            {
                Success = false,
                Message = $"Error getting coins: {ex.Message}"
            };
        }
    }

    public async Task<ApiResponse<decimal>?> GetTotalAdminCoinsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/coins/admin-total");
            return await response.Content.ReadFromJsonAsync<ApiResponse<decimal>>();
        }
        catch
        {
            return null;
        }
    }

    public async Task<ApiResponse<bool>?> GetAdminCommissionStatusAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/coins/admin-commission-status");
            return await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        }
        catch
        {
            return null;
        }
    }

    public async Task<ApiResponse<bool>?> SetAdminCommissionStatusAsync(bool isEnabled)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync("api/coins/admin-commission-status", new { isEnabled });
            return await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        }
        catch
        {
            return null;
        }
    }
}

