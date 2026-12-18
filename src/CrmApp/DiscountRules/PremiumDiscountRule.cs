namespace CrmApp
{
    public class PremiumDiscountRule : IDiscountRule
    {
        private const double DiscountRate = 0.1;
        public double Apply(double price)
        {
            return price - (price * DiscountRate);
        }
    }
}
