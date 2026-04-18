using FoodConnect.Shared.Models;

namespace FoodConnect.Domain.Entities;

public class Restaurant
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    /// <summary>Business contact number for the restaurant (owner registration / admin).</summary>
    public string Phone { get; set; } = string.Empty;
    public RestaurantStatus Status { get; set; } = RestaurantStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public List<Dish> Dishes { get; set; } = new();
    public List<Order> Orders { get; set; } = new();
}

