namespace FoodConnect.Domain.Entities;

public class Review
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int DishId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User Customer { get; set; } = null!;
    public Dish Dish { get; set; } = null!;
}

