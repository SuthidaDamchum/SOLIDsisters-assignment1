namespace CrmApp.Tests;

[Collection("Store")]
public class CustomerCharacterizationTests
{
    private readonly CrmService _svc = new();

    [Fact]
    public void Add_stores_customer_with_new_email()
    {
        //”Jag börjar med en tom kundlista,
        //lägger till en kund via Add och kontrollerar att GetAll hittar kunden i listan.”

        // Arrange
        Store.Customers= new List<Customer>();
        var customer = new Customer { Name = "Test", Email = "anna@example.test" };

       // Act
        _svc.Add(customer);

        // Assert
        Assert.Contains(customer, _svc.GetAll());
    }
}
