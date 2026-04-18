using FoodConnect.Shared.DTOs;
using System.Net.Http.Json;
using System.Net.Http.Headers;

namespace FoodConnect.UI.Services;

public class OrderService : IOrderService
{
    private readonly HttpClient _httpClient;
    private readonly IAuthService _authService;

    public OrderService(HttpClient httpClient, IAuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<ApiResponse<object>?> CreateOrderAsync(object order)
    {
        try
        {
            var token = _authService.GetToken();
            if (string.IsNullOrEmpty(token))
            {
                return new ApiResponse<object>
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

            var response = await _httpClient.PostAsJsonAsync("api/orders", order);
            
            var responseContent = await response.Content.ReadAsStringAsync();
            
            if (!response.IsSuccessStatusCode)
            {
                // Try to deserialize the error response
                try
                {
                    var errorResponse = await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
                    if (errorResponse != null)
                    {
                        return errorResponse;
                    }
                }
                catch
                {
                    // If deserialization fails, return the raw content
                }
                
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Failed to create order: {response.StatusCode}. {responseContent}"
                };
            }
            
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = $"Error creating order: {ex.Message}"
            };
        }
    }

    public async Task<ApiResponse<object>?> GetMyOrdersAsync()
    {
        try
        {
            var token = _authService.GetToken();
            if (string.IsNullOrEmpty(token))
            {
                return new ApiResponse<object>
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

            var response = await _httpClient.GetAsync("api/orders/my-orders");
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = $"Error loading orders: {ex.Message}"
            };
        }
    }

    public async Task<ApiResponse<object>?> GetRestaurantOrdersAsync()
    {
        try
        {
            var token = _authService.GetToken();
            if (!string.IsNullOrEmpty(token))
            {
                if (_httpClient.DefaultRequestHeaders.Contains("Authorization"))
                {
                    _httpClient.DefaultRequestHeaders.Remove("Authorization");
                }
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            
            var response = await _httpClient.GetAsync("api/orders/restaurant-orders");
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch
        {
            return null;
        }
    }

    public async Task<ApiResponse<int>?> GetRestaurantOrdersCountAsync()
    {
        try
        {
            var token = _authService.GetToken();
            if (!string.IsNullOrEmpty(token))
            {
                if (_httpClient.DefaultRequestHeaders.Contains("Authorization"))
                {
                    _httpClient.DefaultRequestHeaders.Remove("Authorization");
                }
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await _httpClient.GetAsync("api/orders/restaurant-orders/count");
            return await response.Content.ReadFromJsonAsync<ApiResponse<int>>();
        }
        catch
        {
            return null;
        }
    }

    public async Task<ApiResponse<object>?> GetRestaurantOrdersByIdAsync(int restaurantId)
    {
        try
        {
            var token = _authService.GetToken();
            if (string.IsNullOrEmpty(token))
            {
                return new ApiResponse<object>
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

            var response = await _httpClient.GetAsync($"api/orders/restaurant/{restaurantId}");
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = $"Error loading orders: {ex.Message}"
            };
        }
    }

    public async Task<ApiResponse<object>?> GetOrderByIdAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/orders/{id}");
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch
        {
            return null;
        }
    }

    public async Task<ApiResponse<bool>?> UpdateOrderStatusAsync(int id, object status)
    {
        try
        {
            var token = _authService.GetToken();
            if (string.IsNullOrEmpty(token))
            {
                return new ApiResponse<bool>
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

            var response = await _httpClient.PutAsJsonAsync($"api/orders/{id}/status", status);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = $"Failed to update order status: {response.StatusCode}. {errorContent}"
                };
            }
            
            return await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<bool>
            {
                Success = false,
                Message = $"Error updating order status: {ex.Message}"
            };
        }
    }

    public async Task<ApiResponse<object>?> GetAllOrdersAsync()
    {
        try
        {
            var token = _authService.GetToken();
            if (string.IsNullOrEmpty(token))
            {
                return new ApiResponse<object>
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

            var response = await _httpClient.GetAsync("api/orders/all");
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Failed to load orders: {response.StatusCode}. {errorContent}"
                };
            }
            
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = $"Error loading orders: {ex.Message}"
            };
        }
    }
}

