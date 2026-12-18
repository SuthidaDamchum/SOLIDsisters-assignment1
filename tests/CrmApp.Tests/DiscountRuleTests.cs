namespace CrmApp.Tests
{
    public class DiscountRuleTests
    {
        [Fact]
        public void PremiumRule_gives_ten_percent_discount()
        {
            // Arrange
            var premiumDiscount = new PremiumDiscountRule();
            var price = 100.0;
            var expected = 90.0;

            // Act
            var result = premiumDiscount.Apply(price);

            // Assert
            Assert.Equal(expected, result);
        }
    }
}
