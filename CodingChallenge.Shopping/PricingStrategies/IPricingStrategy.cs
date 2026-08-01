using System;
using CodingChallenge.Shopping;

namespace CodingChallenge.Shopping.PricingStrategies
{
    public interface IPricingStrategy
    {
        decimal CalculatePrice(CartItem item, DateTime checkoutDate);
    }
}
