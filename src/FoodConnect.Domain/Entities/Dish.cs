using FoodConnect.Shared.Models;

namespace FoodConnect.Domain.Entities;

public class Dish
{
    public int Id { get; set; }
    public int RestaurantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? DiscountPercentage { get; set; }
    public string Category { get; set; } = string.Empty;
    public DishStatus Status { get; set; } = DishStatus.Available;
    public string? ImagePath { get; set; }
    public string? PromoCode { get; set; }
    public decimal? PromoDiscountPercentage { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public Restaurant Restaurant { get; set; } = null!;
    public List<OrderItem> OrderItems { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();
}

