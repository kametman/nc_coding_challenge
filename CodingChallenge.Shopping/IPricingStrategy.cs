using System;

namespace CodingChallenge.Shopping
{
    public interface IPricingStrategy
    {
        decimal CalculatePrice(CartItem item, DateTime checkoutDate);
    }
}
