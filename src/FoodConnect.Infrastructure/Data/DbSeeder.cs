using FoodConnect.Domain.Entities;
using FoodConnect.Shared.Models;
using BCrypt.Net;

namespace FoodConnect.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(FoodConnectDbContext context)
    {
        // Check if database is already seeded
        if (context.Users.Any())
        {
            return;
        }

        // Create Admin User
        var adminUser = new User
        {
            Name = "Admin",
            Email = "danishdeveloper22@gmail.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            Role = UserRole.Admin,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(adminUser);
        await context.SaveChangesAsync();

        // Create Coin account for Admin
        var adminCoin = new Coin
        {
            UserId = adminUser.Id,
            Balance = 0,
            UpdatedAt = DateTime.UtcNow
        };

        context.Coins.Add(adminCoin);
        await context.SaveChangesAsync();

        // Create Sample Restaurant User
        var restaurantUser = new User
        {
            Name = "Restaurant Owner",
            Email = "restaurant@foodconnect.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Restaurant123!"),
            Role = UserRole.Restaurant,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(restaurantUser);
        await context.SaveChangesAsync();

        // Create Coin account for Restaurant
        var restaurantCoin = new Coin
        {
            UserId = restaurantUser.Id,
            Balance = 0,
            UpdatedAt = DateTime.UtcNow
        };

        context.Coins.Add(restaurantCoin);
        await context.SaveChangesAsync();

        // Create Sample Customer User
        var customerUser = new User
        {
            Name = "Customer",
            Email = "customer@foodconnect.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Customer123!"),
            Role = UserRole.Customer,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(customerUser);
        await context.SaveChangesAsync();

        // Create Coin account for Customer
        var customerCoin = new Coin
        {
            UserId = customerUser.Id,
            Balance = 0,
            UpdatedAt = DateTime.UtcNow
        };

        context.Coins.Add(customerCoin);
        await context.SaveChangesAsync();

        // Create Sample Restaurant
        var restaurant = new Restaurant
        {
            UserId = restaurantUser.Id,
            Name = "Sample Restaurant",
            Email = "restaurant@foodconnect.com",
            Address = "Sample address",
            Phone = "+923001234567",
            Status = RestaurantStatus.Approved,
            CreatedAt = DateTime.UtcNow
        };

        context.Restaurants.Add(restaurant);
        await context.SaveChangesAsync();

        // Create Sample Dishes
        var dishes = new List<Dish>
        {
            new Dish
            {
                RestaurantId = restaurant.Id,
                Name = "Burger",
                Description = "Delicious beef burger with fresh vegetables",
                Price = 10.99m,
                Category = "Fast Food",
                Status = DishStatus.Available,
                CreatedAt = DateTime.UtcNow
            },
            new Dish
            {
                RestaurantId = restaurant.Id,
                Name = "Pizza",
                Description = "Classic margherita pizza",
                Price = 15.99m,
                Category = "Italian",
                Status = DishStatus.Available,
                CreatedAt = DateTime.UtcNow
            },
            new Dish
            {
                RestaurantId = restaurant.Id,
                Name = "Pasta",
                Description = "Creamy alfredo pasta",
                Price = 12.99m,
                Category = "Italian",
                Status = DishStatus.Available,
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Dishes.AddRange(dishes);
        await context.SaveChangesAsync();
    }
}

