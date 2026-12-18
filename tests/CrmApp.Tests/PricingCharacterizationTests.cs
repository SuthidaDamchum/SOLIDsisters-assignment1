namespace CrmApp.Tests
{
    public class PricingCharacterizationTests
    {
        [Theory]
        [InlineData("Standard", 100, 125)]
        [InlineData("Premium", 100, 112.5)]
        [InlineData("VIP", 100, 105)]
        [InlineData("Unknown", 100, 125)]
        [InlineData("vip", 100, 125)] // Case sensitivity test
        [InlineData("", 100, 125)] // Empty type test
        [InlineData(null, 100, 125)] // Null type test
        [InlineData("Standard", 0, 0)] // Zero price test
        [InlineData("Standard", -100, -125)] // Negative price test
        [InlineData("Premium", 200.5, 225.5625)] // Decimal price test
        public void Calc_Characterizing_Test(string customerType, double price, double expected)
        {
            // Arrange
            var customer = new Customer { Type = customerType };

            var rules = new Dictionary<string, IDiscountRule>
            {
                ["Premium"] = new PremiumDiscountRule(),
                ["VIP"] = new VipDiscountRule()
            };

            var priceCalculator = new PriceCalculator(rules);

            // Act
            var result = priceCalculator.CalculatePrice(customer, price);
            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void Money_Returns_String_With_Kr_And_More_Than_Two_Decimal_Places()
        {
            // Arrange
            double value = 123.45341;
            // Act
            var result = Helpers.Money(value);
            // Assert
            Assert.Equal("123,45341 kr", result);
        }

        [Theory]
        [InlineData("test@example.com", true)]
        [InlineData("invalid-email", false)]
        [InlineData("@", false)]
        [InlineData("user@domain", true)]
        [InlineData("  ", false)]
        public void IsValidEmail_Returns_True_When_Email_Contains_At_Sign(string email, bool expected)
        {
            var result = Helpers.IsValidEmail(email);

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("John Doe", "Acme Corp", "Standard", "John Doe (Acme Corp)")]
        [InlineData("Jane Smith", "Beta Inc", "Premium", "* Jane Smith (Beta Inc)")]
        [InlineData("Alice Johnson", "Gamma LLC", "VIP", "** Alice Johnson (Gamma LLC)")]
        public void Fmt_Returns_Correct_Format(string name, string company, string type, string expected)
        {
            var customer = new Customer { Name = name, Company = company, Type = type };

            var result = Helpers.Fmt(customer);

            Assert.Equal(expected, result);
        }

    }
}
