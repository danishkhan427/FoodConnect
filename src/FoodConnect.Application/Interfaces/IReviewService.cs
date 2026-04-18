using FoodConnect.Domain.Entities;
using FoodConnect.Shared.DTOs;

namespace FoodConnect.Application.Interfaces;

public interface IReviewService
{
    Task<ApiResponse<Review>> CreateReviewAsync(int customerId, int dishId, int rating, string comment);
    Task<ApiResponse<IEnumerable<Review>>> GetReviewsByDishAsync(int dishId);
    Task<ApiResponse<IEnumerable<Review>>> GetReviewsByCustomerAsync(int customerId);
    Task<ApiResponse<IEnumerable<Review>>> GetAllReviewsAsync();
    Task<ApiResponse<bool>> DeleteReviewAsync(int reviewId);
    Task<ApiResponse<RatingSummaryDto>> GetDishRatingSummaryAsync(int dishId);
    Task<ApiResponse<RatingSummaryDto>> GetRestaurantRatingSummaryAsync(int restaurantId);
}

