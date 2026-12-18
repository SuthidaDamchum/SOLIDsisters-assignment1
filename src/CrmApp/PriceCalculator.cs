namespace CrmApp
{
    public class PriceCalculator
    {
        private readonly Dictionary<string, IDiscountRule> _discountRules;
        private const double VatMultiplier = 1.25;
        public PriceCalculator(Dictionary<string, IDiscountRule> discountRules)
        {
            _discountRules = discountRules;
        }

        public double CalculatePrice(Customer customer, double price)
        {
            if (customer.Type != null && _discountRules.TryGetValue(customer.Type, out var rule))
            {
                price = rule.Apply(price);
            }

            return price * VatMultiplier;
        }
    }
}
