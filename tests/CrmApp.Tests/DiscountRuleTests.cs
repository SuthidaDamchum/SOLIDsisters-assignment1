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

        
        [Fact]
        public void VipRule_gives_sixteen_percent_discount() // 16 % bevarar dagens VIP-pris (84 * 1,25 = 105). Troligen en bugg, rättas i steg 5.
        {
            //Arrange
            var vipDiscount = new VipDiscountRule();
            var price = 100.0;
            var expected = 84.0;

            // Act
            var result = vipDiscount.Apply(price);

            // Assert
            Assert.Equal(expected, result);
        }
    }
}
