using System;

namespace CodingChallenge.Shopping.PricingStrategies
{
    public interface IPricingStrategy
    {
        decimal CalculatePrice(CartItem item, DateTime checkoutDate);
    }
}
