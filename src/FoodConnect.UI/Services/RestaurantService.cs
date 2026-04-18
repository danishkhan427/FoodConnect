using FoodConnect.Shared.DTOs;
using System.Net.Http.Json;

namespace FoodConnect.UI.Services;

public class RestaurantService : IRestaurantService
{
    private readonly HttpClient _httpClient;
    private readonly IAuthService _authService;

    public RestaurantService(HttpClient httpClient, IAuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<ApiResponse<object>?> GetRestaurantsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/restaurants");
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch
        {
            return null;
        }
    }

    public async Task<ApiResponse<object>?> GetPendingRestaurantsAsync()
    {
        try
        {
            EnsureTokenSet();
            var response = await _httpClient.GetAsync("api/restaurants/pending");
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Failed to load pending restaurants. Status: {response.StatusCode}. {errorContent}"
                };
            }
            
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = $"Error loading pending restaurants: {ex.Message}"
            };
        }
    }

    public async Task<ApiResponse<object>?> GetMyRestaurantAsync()
    {
        try
        {
            EnsureTokenSet();
            var response = await _httpClient.GetAsync("api/restaurants/my-restaurant");
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch
        {
            return null;
        }
    }

    public async Task<ApiResponse<object>?> GetRestaurantByIdAsync(int id)
    {
        try
        {
            EnsureTokenSet();
            var response = await _httpClient.GetAsync($"api/restaurants/{id}");
            
            if (!response.IsSuccessStatusCode)
            {
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Failed to load restaurant. Status: {response.StatusCode}"
                };
            }
            
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = $"Error loading restaurant: {ex.Message}"
            };
        }
    }

    public async Task<ApiResponse<bool>?> ApproveRestaurantAsync(int id)
    {
        try
        {
            EnsureTokenSet();
            var response = await _httpClient.PostAsync($"api/restaurants/{id}/approve", null);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = $"Failed to approve restaurant. Status: {response.StatusCode}. {errorContent}"
                };
            }
            
            return await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<bool>
            {
                Success = false,
                Message = $"Error approving restaurant: {ex.Message}"
            };
        }
    }

    public async Task<ApiResponse<bool>?> RejectRestaurantAsync(int id)
    {
        try
        {
            EnsureTokenSet();
            var response = await _httpClient.PostAsync($"api/restaurants/{id}/reject", null);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = $"Failed to reject restaurant. Status: {response.StatusCode}. {errorContent}"
                };
            }
            
            return await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<bool>
            {
                Success = false,
                Message = $"Error rejecting restaurant: {ex.Message}"
            };
        }
    }

    public async Task<ApiResponse<object>?> UpdateRestaurantAsync(int id, UpdateRestaurantRequest request)
    {
        try
        {
            EnsureTokenSet();
            var response = await _httpClient.PutAsJsonAsync($"api/restaurants/{id}", request);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Failed to update restaurant. Status: {response.StatusCode}. {errorContent}"
                };
            }
            
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = $"Error updating restaurant: {ex.Message}"
            };
        }
    }

    public async Task<ApiResponse<bool>?> DeleteRestaurantAsync(int id)
    {
        try
        {
            EnsureTokenSet();
            var response = await _httpClient.DeleteAsync($"api/restaurants/{id}");

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = $"Failed to delete restaurant. Status: {response.StatusCode}. {errorContent}"
                };
            }

            return await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<bool>
            {
                Success = false,
                Message = $"Error deleting restaurant: {ex.Message}"
            };
        }
    }

    private void EnsureTokenSet()
    {
        var token = _authService.GetToken();
        if (!string.IsNullOrEmpty(token))
        {
            // Remove existing authorization header if any
            _httpClient.DefaultRequestHeaders.Remove("Authorization");
            // Set the new authorization header
            _httpClient.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }
        else
        {
            // If no token, remove authorization header
            _httpClient.DefaultRequestHeaders.Remove("Authorization");
        }
    }
}

