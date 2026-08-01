using System;
using System.Collections.Generic;

namespace CodingChallenge.Shopping.Tests
{
    // Pins down GroceryStoreCheckoutCalculator's behavior before the strategy-pattern
    // refactor began. These kept passing, unchanged, once the calculator was rewritten
    // to delegate to pricing strategies -- that's the proof the refactor is
    // behavior-preserving for everything except the two documented, intentional changes.
    //
    // Empty-category ("") and null-category items: PricingStrategyFactory.GetStrategy still
    // throws ArgumentException for both (see PricingStrategyFactoryTests), but Calculate now
    // catches that per-item and restores the original's differentiated fallback -- "" silently
    // contributes nothing (per the original's own "oh no! this should not happen!" comment),
    // null contributes full price, same as any unrecognized category. See the tests below.
    public class GroceryStoreCheckoutCalculatorCharacterizationTests
    {
        private static List<CartItem> ChristmasCart() => new List<CartItem>
        {
            new CartItem {ProductName = "Lights", Category = "Christmas", Price = 5.99m, Quantity = 10},
            new CartItem {ProductName = "Tree", Category = "Christmas", Price = 169m, Quantity = 1},
            new CartItem {ProductName = "Ornaments", Category = "Christmas", Price = 8m, Quantity = 15},
        };

        private static List<CartItem> FoodCart() => new List<CartItem>
        {
            new CartItem {ProductName = "Apple", Category = "Food", Price = 3.27m, Weight = 0.79m},
            new CartItem {ProductName = "Scallop", Category = "Food", Price = 18m, Weight = 1.5m},
            new CartItem {ProductName = "Salad", Category = "Food", Price = 6.99m, Quantity = 1},
            new CartItem {ProductName = "Ground Beef", Category = "Food", Price = 7.99m, Weight = 1.5m},
            new CartItem {ProductName = "Red Wine", Category = "Food", Price = 25.99m, Quantity = 1}
        };

        [Fact]
        public void Calculate_ChristmasMainDemoScenario_MatchesOriginalOutput()
        {
            var calculator = new GroceryStoreCheckoutCalculator();

            var beforeChristmasTiers = calculator.Calculate(ChristmasCart(), new DateTime(2020, 11, 30));
            var afterChristmasTiers = calculator.Calculate(ChristmasCart(), new DateTime(2020, 12, 30));

            Assert.Equal(348.90m, beforeChristmasTiers);
            Assert.Equal(34.890m, afterChristmasTiers);
        }

        [Fact]
        public void Calculate_FoodMainDemoScenario_MatchesOriginalOutput()
        {
            var calculator = new GroceryStoreCheckoutCalculator();

            var regularHourTotal = calculator.Calculate(FoodCart(), new DateTime(2020, 11, 30));
            var seniorHourTotal = calculator.Calculate(FoodCart(), new DateTime(2020, 11, 30, 7, 11, 0));

            Assert.Equal(74.5483m, regularHourTotal);
            Assert.Equal(67.09347m, seniorHourTotal);
        }

        [Fact]
        public void Calculate_ChristmasItem_NonDecember_ReturnsFullPrice()
        {
            var calculator = new GroceryStoreCheckoutCalculator();
            var cart = ChristmasCart();

            var total = calculator.Calculate(cart, new DateTime(2020, 1, 15));

            Assert.Equal(348.90m, total);
        }

        [Fact]
        public void Calculate_ChristmasItem_Dec14_Returns20PercentDiscount()
        {
            var calculator = new GroceryStoreCheckoutCalculator();
            var cart = ChristmasCart();

            var total = calculator.Calculate(cart, new DateTime(2020, 12, 14));

            Assert.Equal(279.12m, total);
        }

        [Fact]
        public void Calculate_ChristmasItem_Dec15_Returns60PercentDiscount()
        {
            var calculator = new GroceryStoreCheckoutCalculator();
            var cart = ChristmasCart();

            var total = calculator.Calculate(cart, new DateTime(2020, 12, 15));

            Assert.Equal(139.56m, total);
        }

        [Fact]
        public void Calculate_ChristmasItem_Dec25_Returns60PercentDiscount()
        {
            var calculator = new GroceryStoreCheckoutCalculator();
            var cart = ChristmasCart();

            var total = calculator.Calculate(cart, new DateTime(2020, 12, 25));

            Assert.Equal(139.56m, total);
        }

        [Fact]
        public void Calculate_ChristmasItem_Dec26_Returns90PercentDiscount()
        {
            var calculator = new GroceryStoreCheckoutCalculator();
            var cart = ChristmasCart();

            var total = calculator.Calculate(cart, new DateTime(2020, 12, 26));

            Assert.Equal(34.89m, total);
        }

        [Fact]
        public void Calculate_FoodItem_Hour6_IsNotSeniorHour()
        {
            var calculator = new GroceryStoreCheckoutCalculator();
            var cart = new List<CartItem> { new CartItem { Category = "Food", Price = 10m, Weight = 2m } };

            var total = calculator.Calculate(cart, new DateTime(2020, 11, 30, 6, 0, 0));

            Assert.Equal(20m, total);
        }

        [Fact]
        public void Calculate_FoodItem_Hour7_IsSeniorHour()
        {
            var calculator = new GroceryStoreCheckoutCalculator();
            var cart = new List<CartItem> { new CartItem { Category = "Food", Price = 10m, Weight = 2m } };

            var total = calculator.Calculate(cart, new DateTime(2020, 11, 30, 7, 0, 0));

            Assert.Equal(18m, total);
        }

        [Fact]
        public void Calculate_FoodItem_Hour8_IsSeniorHour()
        {
            var calculator = new GroceryStoreCheckoutCalculator();
            var cart = new List<CartItem> { new CartItem { Category = "Food", Price = 10m, Weight = 2m } };

            var total = calculator.Calculate(cart, new DateTime(2020, 11, 30, 8, 0, 0));

            Assert.Equal(18m, total);
        }

        [Fact]
        public void Calculate_FoodItem_Hour9_IsNotSeniorHour()
        {
            var calculator = new GroceryStoreCheckoutCalculator();
            var cart = new List<CartItem> { new CartItem { Category = "Food", Price = 10m, Weight = 2m } };

            var total = calculator.Calculate(cart, new DateTime(2020, 11, 30, 9, 0, 0));

            Assert.Equal(20m, total);
        }

        [Fact]
        public void Calculate_FoodItem_QuantityBased_SeniorHour_Applies10PercentDiscount()
        {
            var calculator = new GroceryStoreCheckoutCalculator();
            var cart = new List<CartItem> { new CartItem { Category = "Food", Price = 10m, Quantity = 2 } };

            var total = calculator.Calculate(cart, new DateTime(2020, 11, 30, 7, 0, 0));

            Assert.Equal(18m, total);
        }

        [Fact]
        public void Calculate_FoodItem_WeightTakesPrecedenceOverQuantity_WhenBothAreSet()
        {
            var calculator = new GroceryStoreCheckoutCalculator();
            var cart = new List<CartItem>
            {
                new CartItem { Category = "Food", Price = 10m, Weight = 1.5m, Quantity = 10 }
            };

            var total = calculator.Calculate(cart, new DateTime(2020, 11, 30));

            Assert.Equal(15m, total);
        }

        [Fact]
        public void Calculate_UnrecognizedCategory_FallsBackToFullPrice()
        {
            var calculator = new GroceryStoreCheckoutCalculator();
            var cart = new List<CartItem> { new CartItem { Category = "Electronics", Price = 10m, Quantity = 3 } };

            var total = calculator.Calculate(cart, new DateTime(2020, 12, 30));

            Assert.Equal(30m, total);
        }

        [Fact]
        public void Calculate_NullCategoryItem_FallsBackToFullPrice()
        {
            var calculator = new GroceryStoreCheckoutCalculator();
            var cart = new List<CartItem> { new CartItem { Category = null, Price = 10m, Quantity = 3 } };

            var total = calculator.Calculate(cart, new DateTime(2020, 12, 30));

            Assert.Equal(30m, total);
        }

        [Fact]
        public void Calculate_EmptyCategoryItem_ContributesNothing()
        {
            var calculator = new GroceryStoreCheckoutCalculator();
            var cart = new List<CartItem> { new CartItem { Category = "", Price = 10m, Quantity = 3 } };

            var total = calculator.Calculate(cart, new DateTime(2020, 12, 30));

            Assert.Equal(0m, total);
        }

        [Fact]
        public void Calculate_MixedCart_MissingCategoryItemsDontAbortOtherItems()
        {
            var calculator = new GroceryStoreCheckoutCalculator();
            var cart = new List<CartItem>
            {
                new CartItem { Category = "Food", Price = 6.99m, Quantity = 1 },
                new CartItem { Category = null, Price = 10m, Quantity = 3 },
                new CartItem { Category = "", Price = 5m, Quantity = 1 }
            };

            var total = calculator.Calculate(cart, new DateTime(2020, 11, 30));

            Assert.Equal(36.99m, total);
        }

        [Fact]
        public void Calculate_CategoryIsCaseSensitive_LowercaseChristmasIsNotSpecialCased()
        {
            var calculator = new GroceryStoreCheckoutCalculator();
            var cart = new List<CartItem> { new CartItem { Category = "christmas", Price = 10m, Quantity = 2 } };

            var total = calculator.Calculate(cart, new DateTime(2020, 12, 30));

            Assert.Equal(20m, total);
        }

        [Fact]
        public void Calculate_CategoryIsCaseSensitive_LowercaseFoodIsNotSpecialCased()
        {
            var calculator = new GroceryStoreCheckoutCalculator();
            var cart = new List<CartItem> { new CartItem { Category = "food", Price = 10m, Quantity = 2 } };

            var total = calculator.Calculate(cart, new DateTime(2020, 11, 30, 7, 0, 0));

            Assert.Equal(20m, total);
        }

        [Fact]
        public void Calculate_EmptyCartList_ReturnsZero()
        {
            var calculator = new GroceryStoreCheckoutCalculator();

            var total = calculator.Calculate(new List<CartItem>(), new DateTime(2020, 11, 30));

            Assert.Equal(0m, total);
        }
    }
}
