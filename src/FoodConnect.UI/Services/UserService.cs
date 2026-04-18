using FoodConnect.Shared.DTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace FoodConnect.UI.Services;

public class UserService : IUserService
{
    private static readonly JsonSerializerOptions JsonReadOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly IAuthService _authService;

    public UserService(HttpClient httpClient, IAuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<ApiResponse<object>?> GetAllCustomersAsync()
    {
        try
        {
            EnsureTokenSet();
            var response = await _httpClient.GetAsync("api/users/customers");
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Failed to load customers. Status: {response.StatusCode}. {errorContent}"
                };
            }
            
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = $"Error loading customers: {ex.Message}"
            };
        }
    }

    public async Task<ApiResponse<object>?> GetCustomerByIdAsync(int customerId)
    {
        try
        {
            EnsureTokenSet();
            var response = await _httpClient.GetAsync($"api/users/customers/{customerId}");
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Failed to load customer details. Status: {response.StatusCode}. {errorContent}"
                };
            }
            
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = $"Error loading customer details: {ex.Message}"
            };
        }
    }

    public async Task<ApiResponse<CustomerProfileStatsDto>?> GetMyCustomerStatsAsync()
    {
        try
        {
            var token = _authService.GetToken();
            if (string.IsNullOrEmpty(token))
            {
                return new ApiResponse<CustomerProfileStatsDto>
                {
                    Success = false,
                    Message = "Not authenticated"
                };
            }

            if (_httpClient.DefaultRequestHeaders.Contains("Authorization"))
                _httpClient.DefaultRequestHeaders.Remove("Authorization");
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync("api/users/me/customer-stats");
            if (!response.IsSuccessStatusCode)
            {
                var errText = await response.Content.ReadAsStringAsync();
                return new ApiResponse<CustomerProfileStatsDto>
                {
                    Success = false,
                    Message = string.IsNullOrWhiteSpace(errText)
                        ? $"Profile stats request failed ({(int)response.StatusCode}). Is the API updated and running?"
                        : $"Profile stats failed ({(int)response.StatusCode}): {errText}"
                };
            }

            var body = await response.Content.ReadFromJsonAsync<ApiResponse<CustomerProfileStatsDto>>(JsonReadOptions);
            if (body != null)
                return body;
            return new ApiResponse<CustomerProfileStatsDto>
            {
                Success = false,
                Message = "Empty response from server for profile stats."
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<CustomerProfileStatsDto>
            {
                Success = false,
                Message = $"Error loading profile stats: {ex.Message}"
            };
        }
    }

    public async Task<ApiResponse<bool>?> DeleteCustomerAsync(int customerId)
    {
        try
        {
            EnsureTokenSet();
            var response = await _httpClient.DeleteAsync($"api/users/customers/{customerId}");
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                var errorResponse = await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
                return errorResponse ?? new ApiResponse<bool>
                {
                    Success = false,
                    Message = $"Failed to delete customer. Status: {response.StatusCode}. {errorContent}",
                    Data = false
                };
            }
            
            return await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<bool>
            {
                Success = false,
                Message = $"Error deleting customer: {ex.Message}",
                Data = false
            };
        }
    }

    private void EnsureTokenSet()
    {
        var token = _authService.GetToken();
        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }
    }
}

