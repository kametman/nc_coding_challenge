using System;
using CodingChallenge.Shopping;
using CodingChallenge.Shopping.PricingStrategies;

namespace CodingChallenge.Shopping.Tests.PricingStrategies
{
    public class DefaultPricingStrategyTests
    {
        [Fact]
        public void CalculatePrice_ReturnsPriceTimesQuantity()
        {
            var strategy = new DefaultPricingStrategy();
            var item = new CartItem { ProductName = "Widget", Category = "Widgets", Price = 7.99m, Quantity = 3 };

            var result = strategy.CalculatePrice(item, new DateTime(2020, 11, 30));

            Assert.Equal(23.97m, result);
        }

        [Fact]
        public void CalculatePrice_IgnoresCheckoutDate()
        {
            var strategy = new DefaultPricingStrategy();
            var item = new CartItem { ProductName = "Widget", Category = "Widgets", Price = 10m, Quantity = 2 };

            var beforeChristmas = strategy.CalculatePrice(item, new DateTime(2020, 12, 1));
            var onChristmas = strategy.CalculatePrice(item, new DateTime(2020, 12, 25));

            Assert.Equal(20m, beforeChristmas);
            Assert.Equal(20m, onChristmas);
        }

        [Fact]
        public void CalculatePrice_NullCategory_StillReturnsPriceTimesQuantity()
        {
            var strategy = new DefaultPricingStrategy();
            var item = new CartItem { ProductName = "Widget", Category = null, Price = 4m, Quantity = 5 };

            var result = strategy.CalculatePrice(item, new DateTime(2020, 11, 30));

            Assert.Equal(20m, result);
        }
    }
}
