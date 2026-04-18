using FoodConnect.Shared.DTOs;

namespace FoodConnect.UI.Services;

public interface IReviewService
{
    Task<ApiResponse<object>?> GetReviewsByDishAsync(int dishId);
    Task<ApiResponse<object>?> GetMyReviewsAsync();
    Task<ApiResponse<object>?> CreateReviewAsync(object review);
    Task<ApiResponse<object>?> GetAllReviewsAsync();
    Task<ApiResponse<bool>?> DeleteReviewAsync(int reviewId);
}

