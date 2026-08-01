using System;
using CodingChallenge.Shopping;
using CodingChallenge.Shopping.PricingStrategies;

namespace CodingChallenge.Shopping.Tests.PricingStrategies
{
    public class FoodPricingStrategyTests
    {
        [Fact]
        public void CalculatePrice_WeightedItem_OutsideSeniorHour_ReturnsWeightTimesPrice()
        {
            var strategy = new FoodPricingStrategy();
            var item = new CartItem { ProductName = "Apple", Category = "Food", Price = 3.27m, Weight = 0.79m };

            var result = strategy.CalculatePrice(item, new DateTime(2020, 11, 30, 12, 0, 0));

            Assert.Equal(2.5833m, result);
        }

        [Fact]
        public void CalculatePrice_WeightedItem_DuringSeniorHour_AppliesNinetyPercentDiscount()
        {
            var strategy = new FoodPricingStrategy();
            var item = new CartItem { ProductName = "Apple", Category = "Food", Price = 3.27m, Weight = 0.79m };

            var result = strategy.CalculatePrice(item, new DateTime(2020, 11, 30, 7, 11, 0));

            Assert.Equal(2.32497m, result);
        }

        [Fact]
        public void CalculatePrice_QuantityItem_OutsideSeniorHour_ReturnsQuantityTimesPrice()
        {
            var strategy = new FoodPricingStrategy();
            var item = new CartItem { ProductName = "Salad", Category = "Food", Price = 6.99m, Quantity = 1 };

            var result = strategy.CalculatePrice(item, new DateTime(2020, 11, 30, 12, 0, 0));

            Assert.Equal(6.99m, result);
        }

        [Fact]
        public void CalculatePrice_QuantityItem_DuringSeniorHour_AppliesNinetyPercentDiscount()
        {
            var strategy = new FoodPricingStrategy();
            var item = new CartItem { ProductName = "Salad", Category = "Food", Price = 6.99m, Quantity = 1 };

            var result = strategy.CalculatePrice(item, new DateTime(2020, 11, 30, 7, 11, 0));

            Assert.Equal(6.291m, result);
        }

        [Fact]
        public void CalculatePrice_WeightSetAndQuantitySet_WeightTakesPrecedence()
        {
            var strategy = new FoodPricingStrategy();
            var item = new CartItem { ProductName = "Ground Beef", Category = "Food", Price = 7.99m, Weight = 1.5m, Quantity = 3 };

            var result = strategy.CalculatePrice(item, new DateTime(2020, 11, 30, 12, 0, 0));

            Assert.Equal(11.985m, result);
        }

        [Theory]
        [InlineData(6, false)]
        [InlineData(7, true)]
        [InlineData(8, true)]
        [InlineData(9, false)]
        public void CalculatePrice_SeniorHourBoundaries(int hour, bool discountApplies)
        {
            var strategy = new FoodPricingStrategy();
            var item = new CartItem { ProductName = "Salad", Category = "Food", Price = 10m, Quantity = 1 };

            var result = strategy.CalculatePrice(item, new DateTime(2020, 11, 30, hour, 0, 0));

            Assert.Equal(discountApplies ? 9m : 10m, result);
        }
    }
}
