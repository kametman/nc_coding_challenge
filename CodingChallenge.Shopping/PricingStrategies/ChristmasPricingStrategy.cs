using System;
using CodingChallenge.Shopping;

namespace CodingChallenge.Shopping.PricingStrategies
{
    public class ChristmasPricingStrategy : IPricingStrategy
    {
        public decimal CalculatePrice(CartItem item, DateTime checkoutDate)
        {
            if (checkoutDate.Month != 12)
            {
                return item.Quantity * item.Price;
            }

            var discount = checkoutDate.Day < 15 ? 0.20m
                : checkoutDate.Day <= 25 ? 0.60m
                : 0.90m;

            return item.Quantity * (item.Price - item.Price * discount);
        }
    }
}
