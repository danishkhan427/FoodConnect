namespace FoodConnect.Shared.DTOs;

public class CouponValidateRequest
{
    public string Code { get; set; } = string.Empty;
    public int RestaurantId { get; set; }
    public decimal CartTotal { get; set; }
}

public class CouponValidateResult
{
    public string Code { get; set; } = string.Empty;
    public decimal DiscountPercentage { get; set; }
    public decimal DiscountAmount { get; set; }
    public string Description { get; set; } = string.Empty;
}

