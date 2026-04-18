using FoodConnect.Application.Interfaces;
using FoodConnect.Application.Interfaces.Repositories;
using FoodConnect.Domain.Entities;
using FoodConnect.Shared.DTOs;
using FoodConnect.Shared.Models;
using FoodConnect.Shared.Validation;

namespace FoodConnect.Application.Services;

public class RestaurantService : IRestaurantService
{
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly IUserRepository _userRepository;
    private readonly INotificationService _notificationService;
        private readonly IDishRepository _dishRepository;
        private readonly IOrderRepository _orderRepository;

    public RestaurantService(
        IRestaurantRepository restaurantRepository,
        IUserRepository userRepository,
        INotificationService notificationService,
        IDishRepository dishRepository,
        IOrderRepository orderRepository)
    {
        _restaurantRepository = restaurantRepository;
        _userRepository = userRepository;
        _notificationService = notificationService;
        _dishRepository = dishRepository;
        _orderRepository = orderRepository;
    }

    public async Task<ApiResponse<Restaurant>> CreateRestaurantRequestAsync(int userId, string restaurantName, string email)
    {
        var response = new ApiResponse<Restaurant>();

        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null || user.Role != UserRole.Restaurant)
        {
            response.Success = false;
            response.Message = "Invalid user or role";
            return response;
        }

        var existingRestaurant = await _restaurantRepository.GetByUserIdAsync(userId);
        if (existingRestaurant != null)
        {
            response.Success = false;
            response.Message = "Restaurant already exists for this user";
            return response;
        }

        var restaurant = new Restaurant
        {
            UserId = userId,
            Name = restaurantName,
            Email = email,
            Address = string.Empty,
            Phone = string.Empty,
            Status = RestaurantStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        restaurant = await _restaurantRepository.AddAsync(restaurant);

        // Notify admin
        var adminUsers = await _userRepository.FindAsync(u => u.Role == UserRole.Admin);
        foreach (var admin in adminUsers)
        {
            await _notificationService.CreateNotificationAsync(
                admin.Id,
                "New Restaurant Enrollment",
                $"Restaurant '{restaurantName}' has requested to join the platform."
            );
        }

        response.Success = true;
        response.Message = "Restaurant enrollment request created";
        response.Data = restaurant;

        return response;
    }

    public async Task<ApiResponse<bool>> ApproveRestaurantAsync(int restaurantId)
    {
        var response = new ApiResponse<bool>();

        var restaurant = await _restaurantRepository.GetByIdAsync(restaurantId);
        if (restaurant == null)
        {
            response.Success = false;
            response.Message = "Restaurant not found";
            return response;
        }

        restaurant.Status = RestaurantStatus.Approved;
        restaurant.UpdatedAt = DateTime.UtcNow;
        await _restaurantRepository.UpdateAsync(restaurant);

        // Notify restaurant owner
        await _notificationService.CreateNotificationAsync(
            restaurant.UserId,
            "Restaurant Approved",
            $"Your restaurant '{restaurant.Name}' has been approved!"
        );

        response.Success = true;
        response.Message = "Restaurant approved";
        response.Data = true;

        return response;
    }

    public async Task<ApiResponse<bool>> RejectRestaurantAsync(int restaurantId)
    {
        var response = new ApiResponse<bool>();

        var restaurant = await _restaurantRepository.GetByIdAsync(restaurantId);
        if (restaurant == null)
        {
            response.Success = false;
            response.Message = "Restaurant not found";
            return response;
        }

        restaurant.Status = RestaurantStatus.Rejected;
        restaurant.UpdatedAt = DateTime.UtcNow;
        await _restaurantRepository.UpdateAsync(restaurant);

        // Notify restaurant owner
        await _notificationService.CreateNotificationAsync(
            restaurant.UserId,
            "Restaurant Rejected",
            $"Your restaurant '{restaurant.Name}' enrollment has been rejected."
        );

        response.Success = true;
        response.Message = "Restaurant rejected";
        response.Data = true;

        return response;
    }

    public async Task<ApiResponse<Restaurant>> UpdateRestaurantAsync(int restaurantId, UpdateRestaurantRequest request)
    {
        var response = new ApiResponse<Restaurant>();

        var restaurant = await _restaurantRepository.GetByIdAsync(restaurantId);
        if (restaurant == null)
        {
            response.Success = false;
            response.Message = "Restaurant not found";
            return response;
        }

        // Validate status
        if (request.Status < 1 || request.Status > 3)
        {
            response.Success = false;
            response.Message = "Invalid status. Must be 1 (Pending), 2 (Approved), or 3 (Rejected)";
            return response;
        }

        if (!ContactPhoneValidator.IsValid(request.Phone))
        {
            response.Success = false;
            response.Message = $"Contact number must contain between {ContactPhoneValidator.MinDigits} and {ContactPhoneValidator.MaxDigits} digits.";
            return response;
        }

        // Update restaurant details
        restaurant.Name = request.Name;
        restaurant.Email = request.Email;
        restaurant.Address = request.Address;
        restaurant.Phone = ContactPhoneValidator.Normalize(request.Phone);
        restaurant.Status = (RestaurantStatus)request.Status;
        restaurant.UpdatedAt = DateTime.UtcNow;

        await _restaurantRepository.UpdateAsync(restaurant);

        // Notify restaurant owner if status changed
        if (restaurant.Status == RestaurantStatus.Rejected)
        {
            await _notificationService.CreateNotificationAsync(
                restaurant.UserId,
                "Restaurant Rejected",
                $"Your restaurant '{restaurant.Name}' has been rejected by admin."
            );
        }
        else if (restaurant.Status == RestaurantStatus.Approved)
        {
            await _notificationService.CreateNotificationAsync(
                restaurant.UserId,
                "Restaurant Approved",
                $"Your restaurant '{restaurant.Name}' has been approved by admin."
            );
        }

        response.Success = true;
        response.Message = "Restaurant updated successfully";
        response.Data = restaurant;

        return response;
    }

    public async Task<ApiResponse<IEnumerable<Restaurant>>> GetPendingRestaurantsAsync()
    {
        var restaurants = await _restaurantRepository.GetByStatusAsync(RestaurantStatus.Pending);
        return new ApiResponse<IEnumerable<Restaurant>>
        {
            Success = true,
            Data = restaurants
        };
    }

    public async Task<ApiResponse<IEnumerable<Restaurant>>> GetAllRestaurantsAsync()
    {
        var restaurants = await _restaurantRepository.GetAllAsync();
        return new ApiResponse<IEnumerable<Restaurant>>
        {
            Success = true,
            Data = restaurants
        };
    }

    public async Task<ApiResponse<IEnumerable<Restaurant>>> GetApprovedRestaurantsAsync()
    {
        var restaurants = await _restaurantRepository.GetByStatusAsync(RestaurantStatus.Approved);
        return new ApiResponse<IEnumerable<Restaurant>>
        {
            Success = true,
            Data = restaurants
        };
    }

    public async Task<ApiResponse<Restaurant?>> GetRestaurantByUserIdAsync(int userId)
    {
        var restaurant = await _restaurantRepository.GetByUserIdAsync(userId);
        return new ApiResponse<Restaurant?>
        {
            Success = true,
            Data = restaurant
        };
    }

    public async Task<ApiResponse<Restaurant?>> GetRestaurantByIdAsync(int restaurantId)
    {
        var restaurant = await _restaurantRepository.GetByIdAsync(restaurantId);
        return new ApiResponse<Restaurant?>
        {
            Success = true,
            Data = restaurant
        };
    }

    public async Task<ApiResponse<IEnumerable<Restaurant>>> SearchRestaurantsAsync(string? query, RestaurantStatus? status)
    {
        var restaurants = await _restaurantRepository.SearchAsync(query, status);
        return new ApiResponse<IEnumerable<Restaurant>>
        {
            Success = true,
            Data = restaurants
        };
    }

    public async Task<ApiResponse<bool>> DeleteRestaurantAsync(int restaurantId)
    {
        var response = new ApiResponse<bool>();

        var restaurant = await _restaurantRepository.GetByIdAsync(restaurantId);
        if (restaurant == null)
        {
            response.Success = false;
            response.Message = "Restaurant not found";
            response.Data = false;
            return response;
        }

        // 1) Delete orders for this restaurant (OrderItems cascade from Order)
        var orders = await _orderRepository.GetByRestaurantIdAsync(restaurant.Id);
        foreach (var order in orders)
        {
            await _orderRepository.DeleteAsync(order);
        }

        // 2) Delete all dishes and their related data
        var dishes = await _dishRepository.GetByRestaurantIdAsync(restaurant.Id);
        foreach (var dish in dishes)
        {
            await _dishRepository.DeleteDishWithRelatedDataAsync(dish.Id);
        }

        // 3) Finally delete the restaurant
        await _restaurantRepository.DeleteAsync(restaurant);

        // 4) Optionally delete the associated user account so the email can be reused
        var user = await _userRepository.GetWithRestaurantAsync(restaurant.UserId);
        if (user != null)
        {
            // Delete coin record first (FK is restrictive)
            if (user.Coin != null)
            {
                await _userRepository.DeleteCoinAsync(user.Coin.Id);
            }

            await _userRepository.DeleteAsync(user);
        }

        response.Success = true;
        response.Message = "Restaurant deleted successfully";
        response.Data = true;
        return response;
    }
}

