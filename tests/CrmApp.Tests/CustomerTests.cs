
namespace CrmApp.Tests;

public class CustomerTests
{
    //lägt på steg 3-TDD red-green-refactor
    [Fact]
    public void CanBeArchived_returns_true_for_customer()
    {
        // Arrange
        var customer = new Customer();

        // Act
        var result = customer.CanBeArchived;


        // Assert
        Assert.True(result);
    }

    [Fact]
    public void CanBeArchived_returns_false_for_premium_customer()
    {
        // Arrange
        var customer = new PremiumCustomer();

        // Act
        var result = customer.CanBeArchived;

        // Assert
        Assert.False(result);
    }
}
