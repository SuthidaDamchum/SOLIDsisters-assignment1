namespace CrmApp
{
    public interface IDiscountRule
    {
        double Apply(double price);
    }
}
