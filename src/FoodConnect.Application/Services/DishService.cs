using FoodConnect.Application.Interfaces;
using FoodConnect.Application.Interfaces.Repositories;
using FoodConnect.Domain.Entities;
using FoodConnect.Shared.DTOs;
using FoodConnect.Shared.Models;

namespace FoodConnect.Application.Services;

public class DishService : IDishService
{
    private readonly IDishRepository _dishRepository;
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly IReviewRepository _reviewRepository;

    public DishService(
        IDishRepository dishRepository, 
        IRestaurantRepository restaurantRepository,
        IOrderItemRepository orderItemRepository,
        IReviewRepository reviewRepository)
    {
        _dishRepository = dishRepository;
        _restaurantRepository = restaurantRepository;
        _orderItemRepository = orderItemRepository;
        _reviewRepository = reviewRepository;
    }

    public async Task<ApiResponse<Dish>> CreateDishAsync(int restaurantId, string name, string description, decimal price, decimal? discountPercentage, string category, string? imagePath, string? promoCode, decimal? promoDiscountPercentage)
    {
        var response = new ApiResponse<Dish>();

        try
        {
            var restaurant = await _restaurantRepository.GetByIdAsync(restaurantId);
            if (restaurant == null || restaurant.Status != RestaurantStatus.Approved)
            {
                response.Success = false;
                response.Message = "Restaurant not found or not approved";
                return response;
            }

            // Validate discount percentage
            if (discountPercentage.HasValue && (discountPercentage.Value < 0 || discountPercentage.Value > 100))
            {
                response.Success = false;
                response.Message = "Discount percentage must be between 0 and 100";
                return response;
            }

            // Validate promo discount percentage
            if (promoDiscountPercentage.HasValue && (promoDiscountPercentage.Value < 0 || promoDiscountPercentage.Value > 100))
            {
                response.Success = false;
                response.Message = "Promo discount percentage must be between 0 and 100";
                return response;
            }

            var dish = new Dish
            {
                RestaurantId = restaurantId,
                Name = name ?? string.Empty,
                Description = description ?? string.Empty,
                Price = price,
                DiscountPercentage = discountPercentage,
                Category = category ?? string.Empty,
                PromoCode = string.IsNullOrWhiteSpace(promoCode) ? null : promoCode.Trim().ToUpper(),
                PromoDiscountPercentage = promoDiscountPercentage,
                Status = DishStatus.Available,
                ImagePath = imagePath,
                CreatedAt = DateTime.UtcNow
            };

            dish = await _dishRepository.AddAsync(dish);

            // Clear navigation properties to avoid circular reference issues during JSON serialization
            dish.Restaurant = null!;
            dish.OrderItems = new List<OrderItem>();
            dish.Reviews = new List<Review>();

            response.Success = true;
            response.Message = "Dish created successfully";
            response.Data = dish;

            return response;
        }
        catch (Exception ex)
        {
            response.Success = false;
            response.Message = $"Error creating dish: {ex.Message}";
            response.Errors.Add(ex.ToString());
            return response;
        }
    }

    public async Task<ApiResponse<Dish>> UpdateDishAsync(int dishId, int restaurantId, string? name, string? description, decimal? price, decimal? discountPercentage, string? category, string? imagePath, string? promoCode, decimal? promoDiscountPercentage)
    {
        var response = new ApiResponse<Dish>();

        var dish = await _dishRepository.GetByIdAsync(dishId);
        if (dish == null || dish.RestaurantId != restaurantId)
        {
            response.Success = false;
            response.Message = "Dish not found or unauthorized";
            return response;
        }

        if (!string.IsNullOrEmpty(name))
            dish.Name = name;
        if (!string.IsNullOrEmpty(description))
            dish.Description = description;
        if (price.HasValue)
            dish.Price = price.Value;
        if (discountPercentage.HasValue)
            dish.DiscountPercentage = discountPercentage.Value;
        else if (discountPercentage == null && dish.DiscountPercentage.HasValue)
            dish.DiscountPercentage = null; // Allow clearing discount
        if (!string.IsNullOrEmpty(category))
            dish.Category = category;
        if (imagePath != null)
            dish.ImagePath = imagePath;

        if (promoDiscountPercentage.HasValue)
            dish.PromoDiscountPercentage = promoDiscountPercentage.Value;
        else if (promoDiscountPercentage == null && dish.PromoDiscountPercentage.HasValue)
            dish.PromoDiscountPercentage = null;

        if (promoCode != null)
            dish.PromoCode = string.IsNullOrWhiteSpace(promoCode) ? null : promoCode.Trim().ToUpper();

        dish.UpdatedAt = DateTime.UtcNow;
        await _dishRepository.UpdateAsync(dish);

        // Clear navigation properties to avoid circular reference issues during JSON serialization
        dish.Restaurant = null!;
        dish.OrderItems = new List<OrderItem>();
        dish.Reviews = new List<Review>();

        response.Success = true;
        response.Message = "Dish updated successfully";
        response.Data = dish;

        return response;
    }

    public async Task<ApiResponse<bool>> DeleteDishAsync(int dishId, int restaurantId)
    {
        var response = new ApiResponse<bool>();

        var dish = await _dishRepository.GetByIdAsync(dishId);
        if (dish == null || dish.RestaurantId != restaurantId)
        {
            response.Success = false;
            response.Message = "Dish not found or unauthorized";
            return response;
        }

        try
        {
            // Delete dish and all related data (reviews, order items) in a single transaction
            var deleted = await _dishRepository.DeleteDishWithRelatedDataAsync(dishId);
            
            if (deleted)
            {
                response.Success = true;
                response.Message = "Dish deleted successfully";
                response.Data = true;
            }
            else
            {
                response.Success = false;
                response.Message = "Dish not found or could not be deleted";
                response.Data = false;
            }
        }
        catch (Exception ex)
        {
            response.Success = false;
            response.Message = $"Error deleting dish: {ex.Message}";
            response.Data = false;
        }

        return response;
    }

    public async Task<ApiResponse<IEnumerable<Dish>>> GetDishesByRestaurantAsync(int restaurantId)
    {
        var dishes = await _dishRepository.GetByRestaurantIdAsync(restaurantId);
        
        // Clear circular references to prevent JSON serialization issues
        foreach (var dish in dishes)
        {
            if (dish.Restaurant != null)
            {
                dish.Restaurant.Dishes = new List<Dish>(); // Clear the Dishes collection to break the cycle
            }
            dish.OrderItems = new List<OrderItem>();
            dish.Reviews = new List<Review>();
        }
        
        return new ApiResponse<IEnumerable<Dish>>
        {
            Success = true,
            Data = dishes
        };
    }

    public async Task<ApiResponse<IEnumerable<Dish>>> GetAvailableDishesAsync()
    {
        var dishes = await _dishRepository.GetAvailableDishesAsync();
        
        // Clear circular references to prevent JSON serialization issues
        foreach (var dish in dishes)
        {
            if (dish.Restaurant != null)
            {
                dish.Restaurant.Dishes = new List<Dish>(); // Clear the Dishes collection to break the cycle
            }
            dish.OrderItems = new List<OrderItem>();
            dish.Reviews = new List<Review>();
        }
        
        return new ApiResponse<IEnumerable<Dish>>
        {
            Success = true,
            Data = dishes
        };
    }

    public async Task<ApiResponse<IEnumerable<Dish>>> GetAvailableDishesByRestaurantAsync(int restaurantId)
    {
        var dishes = await _dishRepository.GetAvailableDishesByRestaurantIdAsync(restaurantId);
        
        // Clear circular references to prevent JSON serialization issues
        foreach (var dish in dishes)
        {
            if (dish.Restaurant != null)
            {
                dish.Restaurant.Dishes = new List<Dish>(); // Clear the Dishes collection to break the cycle
            }
            dish.OrderItems = new List<OrderItem>();
            dish.Reviews = new List<Review>();
        }
        
        return new ApiResponse<IEnumerable<Dish>>
        {
            Success = true,
            Data = dishes
        };
    }

    public async Task<ApiResponse<Dish?>> GetDishByIdAsync(int dishId)
    {
        var dish = await _dishRepository.GetByIdAsync(dishId);
        
        // Clear circular references to prevent JSON serialization issues
        if (dish != null)
        {
            if (dish.Restaurant != null)
            {
                dish.Restaurant.Dishes = new List<Dish>(); // Clear the Dishes collection to break the cycle
            }
            dish.OrderItems = new List<OrderItem>();
            dish.Reviews = new List<Review>();
        }
        
        return new ApiResponse<Dish?>
        {
            Success = true,
            Data = dish
        };
    }

    public async Task<ApiResponse<IEnumerable<Dish>>> SearchAvailableDishesAsync(string? query, string? category, int? restaurantId, decimal? minPrice, decimal? maxPrice)
    {
        var dishes = await _dishRepository.SearchAvailableAsync(query, category, restaurantId, minPrice, maxPrice);

        // Clear circular references to prevent JSON serialization issues
        foreach (var dish in dishes)
        {
            if (dish.Restaurant != null)
            {
                dish.Restaurant.Dishes = new List<Dish>();
            }
            dish.OrderItems = new List<OrderItem>();
            dish.Reviews = new List<Review>();
        }

        return new ApiResponse<IEnumerable<Dish>>
        {
            Success = true,
            Data = dishes
        };
    }
}

