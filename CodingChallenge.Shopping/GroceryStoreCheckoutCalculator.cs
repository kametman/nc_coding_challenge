using System;
using System.Collections.Generic;
using CodingChallenge.Shopping.PricingStrategies;

namespace CodingChallenge.Shopping
{
    public class GroceryStoreCheckoutCalculator
    {
        private readonly IPricingStrategyFactory _strategyFactory;

        public GroceryStoreCheckoutCalculator() : this(new PricingStrategyFactory())
        {
        }

        public GroceryStoreCheckoutCalculator(IPricingStrategyFactory strategyFactory)
        {
            _strategyFactory = strategyFactory;
        }

        public decimal Calculate(List<CartItem> carts, DateTime checkOutDate)
        {
            decimal itemTotal = 0m;

            foreach (var item in carts)
            {
                try
                {
                    itemTotal += _strategyFactory.GetStrategy(item.Category).CalculatePrice(item, checkOutDate);
                }
                catch (ArgumentException)
                {
                    if (item.Category == null)
                    {
                        itemTotal += new DefaultPricingStrategy().CalculatePrice(item, checkOutDate);
                    }
                    // item.Category == "": no-op, contributes nothing (matches original behavior)
                }
            }

            return itemTotal;
        }
    }
}
