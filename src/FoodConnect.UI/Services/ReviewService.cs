using FoodConnect.Shared.DTOs;
using System.Net.Http.Json;
using System.Net.Http.Headers;

namespace FoodConnect.UI.Services;

public class ReviewService : IReviewService
{
    private readonly HttpClient _httpClient;
    private readonly IAuthService _authService;

    public ReviewService(HttpClient httpClient, IAuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<ApiResponse<object>?> GetReviewsByDishAsync(int dishId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/reviews/dish/{dishId}");
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch
        {
            return null;
        }
    }

    public async Task<ApiResponse<object>?> GetMyReviewsAsync()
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

            var response = await _httpClient.GetAsync("api/reviews/my-reviews");
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch
        {
            return null;
        }
    }

    public async Task<ApiResponse<object>?> CreateReviewAsync(object review)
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

            var response = await _httpClient.PostAsJsonAsync("api/reviews", review);
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = $"Error creating review: {ex.Message}"
            };
        }
    }

    public async Task<ApiResponse<object>?> GetAllReviewsAsync()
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

            var response = await _httpClient.GetAsync("api/reviews/all");
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Failed to load reviews: {response.StatusCode}. {errorContent}"
                };
            }
            
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = $"Error loading reviews: {ex.Message}"
            };
        }
    }

    public async Task<ApiResponse<bool>?> DeleteReviewAsync(int reviewId)
    {
        try
        {
            var token = _authService.GetToken();
            if (string.IsNullOrEmpty(token))
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Not authenticated",
                    Data = false
                };
            }

            if (_httpClient.DefaultRequestHeaders.Contains("Authorization"))
            {
                _httpClient.DefaultRequestHeaders.Remove("Authorization");
            }
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.DeleteAsync($"api/reviews/{reviewId}");
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                var errorResponse = await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
                return errorResponse ?? new ApiResponse<bool>
                {
                    Success = false,
                    Message = $"Failed to delete review: {response.StatusCode}. {errorContent}",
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
                Message = $"Error deleting review: {ex.Message}",
                Data = false
            };
        }
    }
}

