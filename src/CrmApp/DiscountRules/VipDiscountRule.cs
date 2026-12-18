namespace CrmApp
{
    public class VipDiscountRule : IDiscountRule
    {
        private const double DiscountRate = 0.16;
        public double Apply(double price)
        {
            return price - (price * DiscountRate);
        }
    }
}
