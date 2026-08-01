using System;

namespace CodingChallenge.Shopping.PricingStrategies
{
    public class PricingStrategyFactory : IPricingStrategyFactory
    {
        public IPricingStrategy GetStrategy(string category)
        {
            switch (category)
            {
                case "Christmas":
                    return new ChristmasPricingStrategy();
                case "Food":
                    return new FoodPricingStrategy();
                case null:
                case "":
                    throw new ArgumentException("Category cannot be null or empty.", nameof(category));
                default:
                    return new DefaultPricingStrategy();
            }
        }
    }
}
