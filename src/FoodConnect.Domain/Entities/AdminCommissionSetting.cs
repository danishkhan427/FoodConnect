namespace FoodConnect.Domain.Entities;

public class AdminCommissionSetting
{
    public int Id { get; set; }
    public bool IsEnabled { get; set; } = true;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

