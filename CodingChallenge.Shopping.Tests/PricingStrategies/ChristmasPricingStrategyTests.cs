using System;
using CodingChallenge.Shopping;
using CodingChallenge.Shopping.PricingStrategies;

namespace CodingChallenge.Shopping.Tests.PricingStrategies
{
    public class ChristmasPricingStrategyTests
    {
        [Fact]
        public void CalculatePrice_NonDecember_ReturnsFullPrice()
        {
            var strategy = new ChristmasPricingStrategy();
            var item = new CartItem { ProductName = "Lights", Category = "Christmas", Price = 10m, Quantity = 2 };

            var result = strategy.CalculatePrice(item, new DateTime(2020, 11, 30));

            Assert.Equal(20m, result);
        }

        [Theory]
        [InlineData(14, 16d)]   // < 15: 20% off -> 10 * 0.8 * 2
        [InlineData(15, 8d)]    // 15-25: 60% off -> 10 * 0.4 * 2
        [InlineData(25, 8d)]    // 15-25: 60% off -> 10 * 0.4 * 2
        [InlineData(26, 2d)]    // > 25: 90% off -> 10 * 0.1 * 2
        public void CalculatePrice_December_AppliesTieredDiscount(int day, double expected)
        {
            var strategy = new ChristmasPricingStrategy();
            var item = new CartItem { ProductName = "Lights", Category = "Christmas", Price = 10m, Quantity = 2 };

            var result = strategy.CalculatePrice(item, new DateTime(2020, 12, day));

            Assert.Equal((decimal)expected, result);
        }
    }
}
