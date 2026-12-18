namespace CrmApp;

public static class Pricing
{
    public static double Calc(Customer c, double price)
    {
        double result;
        if (c.Type == "Standard")
        {
            result = price * 1.25;
        }
        else if (c.Type == "Premium")
        {
            result = (price - price * 0.1) * 1.25;
        }
        else if (c.Type == "VIP")
        {
            result = price * 1.25 - price * 0.2;
        }
        else
        {
            result = price * 1.25;
        }
        return result;
    }
}
