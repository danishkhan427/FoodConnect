using FoodConnect.Application.Interfaces;
using FoodConnect.Application.Interfaces.Repositories;
using FoodConnect.Domain.Entities;
using FoodConnect.Shared.DTOs;
using System.Net;
using Microsoft.Extensions.Logging;

namespace FoodConnect.Application.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IDishRepository _dishRepository;
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly IUserRepository _userRepository;
    private readonly IEmailService _emailService;
    private readonly ILogger<ReviewService> _logger;

    public ReviewService(
        IReviewRepository reviewRepository, 
        IDishRepository dishRepository,
        IRestaurantRepository restaurantRepository,
        IUserRepository userRepository,
        IEmailService emailService,
        ILogger<ReviewService> logger)
    {
        _reviewRepository = reviewRepository;
        _dishRepository = dishRepository;
        _restaurantRepository = restaurantRepository;
        _userRepository = userRepository;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<ApiResponse<Review>> CreateReviewAsync(int customerId, int dishId, int rating, string comment)
    {
        var response = new ApiResponse<Review>();

        if (rating < 1 || rating > 5)
        {
            response.Success = false;
            response.Message = "Rating must be between 1 and 5";
            return response;
        }

        var dish = await _dishRepository.GetByIdAsync(dishId);
        if (dish == null)
        {
            response.Success = false;
            response.Message = "Dish not found";
            return response;
        }

        // Get customer info for email
        var customer = await _userRepository.GetByIdAsync(customerId);
        if (customer == null)
        {
            response.Success = false;
            response.Message = "Customer not found";
            return response;
        }

        var review = new Review
        {
            CustomerId = customerId,
            DishId = dishId,
            Rating = rating,
            Comment = comment,
            CreatedAt = DateTime.UtcNow
        };

        review = await _reviewRepository.AddAsync(review);

        // Send email notification to restaurant owner
        try
        {
            var restaurant = await _restaurantRepository.GetByIdAsync(dish.RestaurantId);
            if (restaurant != null)
            {
                var restaurantOwner = await _userRepository.GetByIdAsync(restaurant.UserId);
                if (restaurantOwner != null && !string.IsNullOrEmpty(restaurantOwner.Email))
                {
                    var stars = new string('⭐', rating);
                    var emailSubject = $"New Review Received - {dish.Name}";
                    var commentSection = string.IsNullOrWhiteSpace(comment) 
                        ? "" 
                        : $"<p style='margin: 10px 0 0 0;'><strong>Comment:</strong> {WebUtility.HtmlEncode(comment)}</p>";
                    
                    var emailBody = $@"
                        <html>
                        <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                            <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 10px;'>
                                <h2 style='color: #7B1FA2;'>New Review Received!</h2>
                                <p>Hello {WebUtility.HtmlEncode(restaurantOwner.Name)},</p>
                                <p>A customer has left a review for your dish <strong>{WebUtility.HtmlEncode(dish.Name)}</strong> at <strong>{WebUtility.HtmlEncode(restaurant.Name)}</strong>.</p>
                                
                                <div style='background-color: #f5f5f5; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                                    <p style='margin: 0;'><strong>Rating:</strong> {stars} ({rating}/5)</p>
                                    <p style='margin: 10px 0 0 0;'><strong>Customer:</strong> {WebUtility.HtmlEncode(customer.Name)}</p>
                                    {commentSection}
                                    <p style='margin: 10px 0 0 0;'><strong>Date:</strong> {DateTime.UtcNow:MMMM dd, yyyy 'at' hh:mm tt} UTC</p>
                                </div>
                                
                                <p>Thank you for being part of FoodConnect!</p>
                                <p style='color: #666; font-size: 12px; margin-top: 30px;'>
                                    This is an automated email from FoodConnect. Please do not reply to this email.
                                </p>
                            </div>
                        </body>
                        </html>";

                    await _emailService.SendEmailAsync(restaurantOwner.Email, emailSubject, emailBody);
                    _logger.LogInformation("Review notification email sent to restaurant owner: {Email}", restaurantOwner.Email);
                }
            }
        }
        catch (Exception ex)
        {
            // Log error but don't fail the review creation
            _logger.LogError(ex, "Error sending review notification email");
        }

        response.Success = true;
        response.Message = "Review created successfully";
        response.Data = review;

        return response;
    }

    public async Task<ApiResponse<IEnumerable<Review>>> GetReviewsByDishAsync(int dishId)
    {
        var reviews = await _reviewRepository.GetByDishIdAsync(dishId);
        return new ApiResponse<IEnumerable<Review>>
        {
            Success = true,
            Data = reviews
        };
    }

    public async Task<ApiResponse<IEnumerable<Review>>> GetReviewsByCustomerAsync(int customerId)
    {
        var reviews = await _reviewRepository.GetByCustomerIdAsync(customerId);
        return new ApiResponse<IEnumerable<Review>>
        {
            Success = true,
            Data = reviews
        };
    }

    public async Task<ApiResponse<IEnumerable<Review>>> GetAllReviewsAsync()
    {
        var reviews = await _reviewRepository.GetAllAsync();
        return new ApiResponse<IEnumerable<Review>>
        {
            Success = true,
            Data = reviews
        };
    }

    public async Task<ApiResponse<bool>> DeleteReviewAsync(int reviewId)
    {
        var response = new ApiResponse<bool>();

        var review = await _reviewRepository.GetByIdAsync(reviewId);
        if (review == null)
        {
            response.Success = false;
            response.Message = "Review not found";
            response.Data = false;
            return response;
        }

        await _reviewRepository.DeleteAsync(review);
        
        response.Success = true;
        response.Message = "Review deleted successfully";
        response.Data = true;
        return response;
    }

    public async Task<ApiResponse<RatingSummaryDto>> GetDishRatingSummaryAsync(int dishId)
    {
        var (averageRating, reviewCount) = await _reviewRepository.GetDishRatingSummaryAsync(dishId);
        return new ApiResponse<RatingSummaryDto>
        {
            Success = true,
            Data = new RatingSummaryDto
            {
                AverageRating = averageRating,
                ReviewCount = reviewCount
            }
        };
    }

    public async Task<ApiResponse<RatingSummaryDto>> GetRestaurantRatingSummaryAsync(int restaurantId)
    {
        var (averageRating, reviewCount) = await _reviewRepository.GetRestaurantRatingSummaryAsync(restaurantId);
        return new ApiResponse<RatingSummaryDto>
        {
            Success = true,
            Data = new RatingSummaryDto
            {
                AverageRating = averageRating,
                ReviewCount = reviewCount
            }
        };
    }
}

