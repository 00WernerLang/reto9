using reto9.Models;

namespace reto9.Service;

public class DiscountService
{
    private readonly string[] _premiumBrands = { "Nike", "Adidas" };

    public DiscountResponse CalculateDiscount(DiscountRequest request)
    {
        decimal discountPercentage = 0;
        string discountReason = "No discount applied";

        // Regla 1: Primera compra - 25% de descuento (máxima prioridad)
        if (request.IsFirstPurchase)
        {
            discountPercentage = 25;
            discountReason = "First purchase discount (25%)";
        }
        // Regla 2: Zapato de temporada pasada - 20% de descuento
        else if (request.ShoeSeason.Equals("past", StringComparison.OrdinalIgnoreCase))
        {
            discountPercentage = 20;
            discountReason = "Past season discount (20%)";
        }
        // Regla 3: Miembro premium - 15% de descuento
        else if (request.MembershipStatus.Equals("premium", StringComparison.OrdinalIgnoreCase))
        {
            discountPercentage = 15;
            discountReason = "Premium member discount (15%)";
        }
        // Regla 4: Marca específica (Nike, Adidas) - 10% de descuento
        else if (_premiumBrands.Any(brand => 
                     brand.Equals(request.ShoeBrand, StringComparison.OrdinalIgnoreCase)))
        {
            discountPercentage = 10;
            discountReason = $"Brand discount for {request.ShoeBrand} (10%)";
        }

        decimal discountAmount = request.OriginalPrice * (discountPercentage / 100);
        decimal discountedPrice = request.OriginalPrice - discountAmount;

        return new DiscountResponse
        {
            OriginalPrice = request.OriginalPrice,
            DiscountedPrice = discountedPrice,
            DiscountPercentage = discountPercentage,
            DiscountReason = discountReason,
            DiscountApplied = discountPercentage > 0
        };
    }
}