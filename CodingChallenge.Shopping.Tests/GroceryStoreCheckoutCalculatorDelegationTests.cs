using System;
using System.Collections.Generic;
using CodingChallenge.Shopping.PricingStrategies;

namespace CodingChallenge.Shopping.Tests
{
    // Verifies GroceryStoreCheckoutCalculator's orchestration logic in isolation from real
    // strategy behavior: it asks the injected factory for a strategy per item's category,
    // then sums whatever each strategy returns. Real strategy math is covered by each
    // strategy's own tests; parity with the original monolithic implementation is covered
    // by GroceryStoreCheckoutCalculatorCharacterizationTests.
    public class GroceryStoreCheckoutCalculatorDelegationTests
    {
        private class FakePricingStrategy : IPricingStrategy
        {
            private readonly decimal _result;
            public CartItem ReceivedItem { get; private set; }
            public DateTime ReceivedCheckoutDate { get; private set; }

            public FakePricingStrategy(decimal result) => _result = result;

            public decimal CalculatePrice(CartItem item, DateTime checkoutDate)
            {
                ReceivedItem = item;
                ReceivedCheckoutDate = checkoutDate;
                return _result;
            }
        }

        private class FakePricingStrategyFactory : IPricingStrategyFactory
        {
            private readonly Dictionary<string, FakePricingStrategy> _strategiesByCategory;
            public List<string> RequestedCategories { get; } = new List<string>();

            public FakePricingStrategyFactory(Dictionary<string, FakePricingStrategy> strategiesByCategory)
            {
                _strategiesByCategory = strategiesByCategory;
            }

            public IPricingStrategy GetStrategy(string category)
            {
                RequestedCategories.Add(category);
                return _strategiesByCategory[category];
            }
        }

        [Fact]
        public void Calculate_EmptyCart_ReturnsZero()
        {
            var factory = new FakePricingStrategyFactory(new Dictionary<string, FakePricingStrategy>());
            var calculator = new GroceryStoreCheckoutCalculator(factory);

            var result = calculator.Calculate(new List<CartItem>(), new DateTime(2020, 11, 30));

            Assert.Equal(0m, result);
        }

        [Fact]
        public void Calculate_SumsResultsFromEachItemsStrategy()
        {
            var christmasStrategy = new FakePricingStrategy(10m);
            var foodStrategy = new FakePricingStrategy(2.5m);
            var factory = new FakePricingStrategyFactory(new Dictionary<string, FakePricingStrategy>
            {
                ["Christmas"] = christmasStrategy,
                ["Food"] = foodStrategy,
            });
            var calculator = new GroceryStoreCheckoutCalculator(factory);
            var carts = new List<CartItem>
            {
                new CartItem { ProductName = "Tree", Category = "Christmas", Price = 169m, Quantity = 1 },
                new CartItem { ProductName = "Apple", Category = "Food", Price = 3.27m, Weight = 0.79m },
            };

            var result = calculator.Calculate(carts, new DateTime(2020, 11, 30));

            Assert.Equal(12.5m, result);
        }

        [Fact]
        public void Calculate_RequestsStrategyByEachItemsCategory()
        {
            var strategy = new FakePricingStrategy(1m);
            var factory = new FakePricingStrategyFactory(new Dictionary<string, FakePricingStrategy>
            {
                ["Christmas"] = strategy,
                ["Food"] = strategy,
            });
            var calculator = new GroceryStoreCheckoutCalculator(factory);
            var carts = new List<CartItem>
            {
                new CartItem { ProductName = "Tree", Category = "Christmas", Price = 169m, Quantity = 1 },
                new CartItem { ProductName = "Apple", Category = "Food", Price = 3.27m, Weight = 0.79m },
            };

            calculator.Calculate(carts, new DateTime(2020, 11, 30));

            Assert.Equal(new[] { "Christmas", "Food" }, factory.RequestedCategories);
        }

        [Fact]
        public void Calculate_PassesItemAndCheckoutDateThroughToStrategy()
        {
            var strategy = new FakePricingStrategy(1m);
            var factory = new FakePricingStrategyFactory(new Dictionary<string, FakePricingStrategy>
            {
                ["Christmas"] = strategy,
            });
            var calculator = new GroceryStoreCheckoutCalculator(factory);
            var item = new CartItem { ProductName = "Tree", Category = "Christmas", Price = 169m, Quantity = 1 };
            var checkoutDate = new DateTime(2020, 12, 20);

            calculator.Calculate(new List<CartItem> { item }, checkoutDate);

            Assert.Same(item, strategy.ReceivedItem);
            Assert.Equal(checkoutDate, strategy.ReceivedCheckoutDate);
        }
    }
}
