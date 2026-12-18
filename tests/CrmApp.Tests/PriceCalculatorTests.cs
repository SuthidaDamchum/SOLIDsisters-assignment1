
namespace CrmApp.Tests
{
    public class PriceCalculatorTests
    {
        [Fact]
        public void PremiumCustomer_gets_ten_percent_discount_before_vat()
        {
            // Arrange
            var customer = new Customer { Type = "Premium" };
            var rules = new Dictionary<string, IDiscountRule>
            {
                ["Premium"] = new PremiumDiscountRule()
            };

            var price = 100.0;
            var expected = 112.5;

            var priceCalculator = new PriceCalculator(rules);

            // Act

            var result = priceCalculator.CalculatePrice(customer, price);


            // Assert

            Assert.Equal(expected, result);

        }

    }
}
