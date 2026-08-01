using System;
using CodingChallenge.Shopping;

namespace CodingChallenge.Shopping.PricingStrategies
{
    public class DefaultPricingStrategy : IPricingStrategy
    {
        public decimal CalculatePrice(CartItem item, DateTime checkoutDate)
        {
            return item.Price * item.Quantity;
        }
    }
}
