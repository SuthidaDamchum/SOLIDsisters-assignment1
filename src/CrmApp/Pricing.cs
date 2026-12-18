namespace CrmApp;

public static class Pricing
{
    private const double VatMultiplier = 1.25;
    private const double PremiumDiscount = 0.1;
    private const double VipDiscount = 0.2;

    public static double Calc(Customer c, double price)
    {
        double result;
        if (c.Type == "Standard")
        {
            result = price * VatMultiplier;
        }
        else if (c.Type == "Premium")
        {
            result = (price - price * PremiumDiscount) * VatMultiplier;
        }
        else if (c.Type == "VIP")
        {
            result = price * VatMultiplier - price * VipDiscount;
        }
        else
        {
            result = price * VatMultiplier;
        }
        return result;
    }
}
