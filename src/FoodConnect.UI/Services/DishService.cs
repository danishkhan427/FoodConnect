using FoodConnect.Shared.DTOs;
using System.Net.Http.Json;

namespace FoodConnect.UI.Services;

public class DishService : IDishService
{
    private readonly HttpClient _httpClient;
    private readonly IAuthService _authService;

    public DishService(HttpClient httpClient, IAuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<ApiResponse<object>?> GetDishesAsync(int? restaurantId = null)
    {
        try
        {
            var url = restaurantId.HasValue 
                ? $"api/dishes?restaurantId={restaurantId.Value}" 
                : "api/dishes";
            var response = await _httpClient.GetAsync(url);
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch
        {
            return null;
        }
    }

    public async Task<ApiResponse<object>?> GetMyDishesAsync()
    {
        try
        {
            EnsureTokenSet();
            var response = await _httpClient.GetAsync("api/dishes/my-dishes");
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch
        {
            return null;
        }
    }

    public async Task<ApiResponse<object>?> GetDishByIdAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/dishes/{id}");
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch
        {
            return null;
        }
    }

    public async Task<ApiResponse<object>?> CreateDishAsync(object dish)
    {
        try
        {
            // Ensure token is set before making the request
            var token = _authService.GetToken();
            if (string.IsNullOrEmpty(token))
            {
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = "You are not authenticated. Please login again."
                };
            }

            // Remove existing authorization header
            if (_httpClient.DefaultRequestHeaders.Contains("Authorization"))
            {
                _httpClient.DefaultRequestHeaders.Remove("Authorization");
            }
            
            // Set the authorization header
            _httpClient.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            
            var response = await _httpClient.PostAsJsonAsync("api/dishes", dish);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                
                // If unauthorized, clear token
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    _authService.ClearToken();
                }
                
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Failed to create dish. Status: {response.StatusCode}. {errorContent}"
                };
            }
            
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = $"Error creating dish: {ex.Message}"
            };
        }
    }

    public async Task<ApiResponse<object>?> UpdateDishAsync(int id, object dish)
    {
        try
        {
            EnsureTokenSet();
            var response = await _httpClient.PutAsJsonAsync($"api/dishes/{id}", dish);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Failed to update dish. Status: {response.StatusCode}. {errorContent}"
                };
            }
            
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = $"Error updating dish: {ex.Message}"
            };
        }
    }

    public async Task<ApiResponse<bool>?> DeleteDishAsync(int id)
    {
        try
        {
            EnsureTokenSet();
            var response = await _httpClient.DeleteAsync($"api/dishes/{id}");
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = $"Failed to delete dish. Status: {response.StatusCode}. {errorContent}"
                };
            }
            
            return await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<bool>
            {
                Success = false,
                Message = $"Error deleting dish: {ex.Message}"
            };
        }
    }

    private void EnsureTokenSet()
    {
        var token = _authService.GetToken();
        if (!string.IsNullOrEmpty(token))
        {
            // Remove existing authorization header if any
            if (_httpClient.DefaultRequestHeaders.Contains("Authorization"))
            {
                _httpClient.DefaultRequestHeaders.Remove("Authorization");
            }
            // Set the new authorization header
            _httpClient.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }
        else
        {
            // If no token, remove authorization header
            if (_httpClient.DefaultRequestHeaders.Contains("Authorization"))
            {
                _httpClient.DefaultRequestHeaders.Remove("Authorization");
            }
        }
    }
}

