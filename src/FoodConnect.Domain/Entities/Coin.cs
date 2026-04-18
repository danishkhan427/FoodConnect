namespace FoodConnect.Domain.Entities;

public class Coin
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public decimal Balance { get; set; } = 0;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User User { get; set; } = null!;
}

