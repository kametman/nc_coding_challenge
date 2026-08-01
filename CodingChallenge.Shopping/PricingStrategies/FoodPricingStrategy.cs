using System;
using CodingChallenge.Shopping;

namespace CodingChallenge.Shopping.PricingStrategies
{
    public class FoodPricingStrategy : IPricingStrategy
    {
        private const decimal SeniorDiscountMultiplier = 0.9m;

        public decimal CalculatePrice(CartItem item, DateTime checkoutDate)
        {
            var isSeniorHour = checkoutDate.TimeOfDay.Hours > 6 && checkoutDate.TimeOfDay.Hours <= 8;
            var quantity = item.Weight != 0 ? item.Weight : item.Quantity;

            return isSeniorHour
                ? quantity * item.Price * SeniorDiscountMultiplier
                : quantity * item.Price;
        }
    }
}
