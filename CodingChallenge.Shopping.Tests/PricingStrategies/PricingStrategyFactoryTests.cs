using System;
using CodingChallenge.Shopping.PricingStrategies;

namespace CodingChallenge.Shopping.Tests.PricingStrategies
{
    public class PricingStrategyFactoryTests
    {
        [Fact]
        public void GetStrategy_Christmas_ReturnsChristmasPricingStrategy()
        {
            var factory = new PricingStrategyFactory();

            var strategy = factory.GetStrategy("Christmas");

            Assert.IsType<ChristmasPricingStrategy>(strategy);
        }

        [Fact]
        public void GetStrategy_Food_ReturnsFoodPricingStrategy()
        {
            var factory = new PricingStrategyFactory();

            var strategy = factory.GetStrategy("Food");

            Assert.IsType<FoodPricingStrategy>(strategy);
        }

        [Fact]
        public void GetStrategy_UnrecognizedCategory_ReturnsDefaultPricingStrategy()
        {
            var factory = new PricingStrategyFactory();

            var strategy = factory.GetStrategy("Electronics");

            Assert.IsType<DefaultPricingStrategy>(strategy);
        }

        [Fact]
        public void GetStrategy_NullCategory_ThrowsArgumentException()
        {
            var factory = new PricingStrategyFactory();

            Assert.Throws<ArgumentException>(() => factory.GetStrategy(null));
        }

        [Fact]
        public void GetStrategy_EmptyCategory_ThrowsArgumentException()
        {
            var factory = new PricingStrategyFactory();

            Assert.Throws<ArgumentException>(() => factory.GetStrategy(""));
        }

        [Fact]
        public void GetStrategy_LowercaseChristmas_ReturnsDefaultPricingStrategy()
        {
            var factory = new PricingStrategyFactory();

            var strategy = factory.GetStrategy("christmas");

            Assert.IsType<DefaultPricingStrategy>(strategy);
        }

        [Fact]
        public void GetStrategy_LowercaseFood_ReturnsDefaultPricingStrategy()
        {
            var factory = new PricingStrategyFactory();

            var strategy = factory.GetStrategy("food");

            Assert.IsType<DefaultPricingStrategy>(strategy);
        }
    }
}
