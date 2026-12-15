using CrmApp.Components.Pages;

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
        Store.Customers = new List<Customer>();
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

    //Det saknas tester för Update-metoden.
    //Syftet med karakteriseringstester: 
    //Låsa beteendet på de delar du planerar att refaktorera i steg 3. //TODO : Så, lägg tll tester för update
    //TODO : vad är old? refactor variablens namn till oldCustomer(?) för tydlighet.

    [Fact]
    public void Update_changes_details_of_existing_customer()
    {
        // Arrange
        Store.Customers = new List<Customer>
        {
            new Customer
            {
                Id = 1,
                Name = "Anna",
                Email = "anna@example.test",
                Company = "Exempel AB",
                DealValue = 1250
            }
        };

            var newDetails = new Customer
            {
                Id = 1,
                Name = "Lisa",
                Email = "lisa@example.test",
                Company = "Nya Bolaget AB",
                DealValue = 2000
            };

        // Act
        _svc.Update(newDetails);

        //Assert
        var updatedCustomer = _svc.GetById(newDetails.Id);
        Assert.NotNull(updatedCustomer);
        Assert.Equal("Lisa", updatedCustomer.Name);
        Assert.Equal("lisa@example.test", updatedCustomer.Email);
        Assert.Equal("Nya Bolaget AB", updatedCustomer.Company);
        Assert.Equal(2000, updatedCustomer.DealValue);
    }

    //Email måste innehålla "@"

    [Fact]
    public void Update_throws_when_email_has_no_at_sign()
    {
        // Arrange
        Store.Customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna", Email = "anna@example.test" }
        };
            var updatedCustomer = new Customer { Id = 1, Name = "Lisa", Email = "invalidemail" };


        //Assert & Act
        Assert.Throws<InvalidOperationException>(() => _svc.Update(updatedCustomer));
    }

    //Namn får inte vara tomt
    [Fact]
    public void Update_throws_when_name_is_empty()
    {
        // Arrange
        Store.Customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna", Email = "anna@example.test" }
        };

        var updatedCustomer = new Customer { Id = 1, Name = "", Email = "anna@example.test" };

        //Assert & Act
        Assert.Throws<InvalidOperationException>(() => _svc.Update(updatedCustomer));
    }


    // För ID som inte finns:

    [Fact]
    public void Update_does_nothing_when_customer_id_does_not_exist()
    {
        // Arrange
        Store.Customers = new List<Customer>
        {
        new Customer { Id = 1, Name = "Anna", Email = "anna@example.test" }
        };

        var updateRequest = new Customer { Id = 99, Name = "Lisa", Email = "lisa@example.test" };

        // Act
        _svc.Update(updateRequest);

        // Assert
        var customer = _svc.GetById(1);
        Assert.NotNull(customer);
        Assert.Equal("Anna", customer.Name);
        Assert.Null(_svc.GetById(99));
     }

    }
