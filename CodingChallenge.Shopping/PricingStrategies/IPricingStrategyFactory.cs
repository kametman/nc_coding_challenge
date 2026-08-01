namespace CodingChallenge.Shopping.PricingStrategies
{
    public interface IPricingStrategyFactory
    {
        IPricingStrategy GetStrategy(string category);
    }
}
