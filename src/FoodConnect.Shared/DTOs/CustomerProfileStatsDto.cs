namespace FoodConnect.Shared.DTOs;

/// <summary>Lightweight aggregates for the customer profile page (avoids loading full order/review lists).</summary>
public class CustomerProfileStatsDto
{
    public decimal CoinBalance { get; set; }
    public int OrderCount { get; set; }
    public decimal TotalSpent { get; set; }
    public int ReviewCount { get; set; }
    public DateTime MemberSince { get; set; }
}
