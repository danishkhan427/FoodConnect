using FoodConnect.Shared.Models;

namespace FoodConnect.Domain.Entities;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int RestaurantId { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    // Customer delivery information
    public string FullName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? SpecialInstructions { get; set; }

    // Navigation properties
    public User Customer { get; set; } = null!;
    public Restaurant Restaurant { get; set; } = null!;
    public List<OrderItem> OrderItems { get; set; } = new();
}

