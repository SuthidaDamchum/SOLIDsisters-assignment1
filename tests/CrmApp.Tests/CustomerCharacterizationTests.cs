namespace CrmApp.Tests;

[Collection("Store")]
public class CustomerCharacterizationTests
{
    private readonly CrmService _svc = new();

    [Fact]
    public void Add_stores_customer_with_new_email()
    {
        //Jag börjar med en tom kundlista,
        //lägger till en kund via Add och
        //kontrollerar att GetAll hittar kunden i listan.”

        // Arrange
        Store.Customers= new List<Customer>();
        var customer = new Customer { Name = "Test", Email = "anna@example.test" };

       // Act
        _svc.Add(customer);

        // Assert
        Assert.Contains(customer, _svc.GetAll());
    }

    [Fact]
    public void Add_throws_when_email_already_exists()
    {
        // Arrange
        Store.Customers = new List<Customer>
    {
        new Customer { Id = 1, Name = "Anna", Email = "anna@example.test" }
    };

        var newCustomer = new Customer { Name = "Lisa", Email = "anna@example.test" };

        // Act & Assert ( För exceptions är Assert.Throws() är tillsammans) 
        Assert.Throws<InvalidOperationException>(() => _svc.Add(newCustomer));
    }
}
