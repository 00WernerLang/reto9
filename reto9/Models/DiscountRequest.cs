namespace reto9.Models;

public class DiscountRequest
{
    public string MembershipStatus { get; set; } = string.Empty;
    public string ShoeBrand { get; set; } = string.Empty;
    public string ShoeSeason { get; set; } = string.Empty;
    public bool IsFirstPurchase { get; set; }
    public decimal OriginalPrice { get; set; }
}