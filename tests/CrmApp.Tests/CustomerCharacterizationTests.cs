
namespace CrmApp.Tests;

[Collection("Store")]
public class CustomerCharacterizationTests
{
    private readonly CrmService _crmService = new();
   
    [Fact]
    public void Add_stores_customer_with_new_email()
    {
       
        // Arrange
        Store.Customers = new List<Customer>();
        var customer = new Customer { Name = "Test", Email = "anna@example.test" };

        // Act
        _crmService.Add(customer);

        // Assert
        Assert.Contains(customer, _crmService.GetAll());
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
        Assert.Throws<InvalidOperationException>(() => _crmService.Add(newCustomer));
    }

    //Det saknas tester för Update-metoden.
    //TODO : Så, lägg tll tester för update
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
        _crmService.Update(newDetails);

        //Assert
        var updatedCustomer = _crmService.GetById(newDetails.Id);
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
        Assert.Throws<InvalidOperationException>(() => _crmService.Update(updatedCustomer));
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
        Assert.Throws<InvalidOperationException>(() => _crmService.Update(updatedCustomer));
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
        _crmService.Update(updateRequest);

        // Assert
        var customer = _crmService.GetById(1);
        Assert.NotNull(customer);
        Assert.Equal("Anna", customer.Name);
        Assert.Null(_crmService.GetById(99));
    }

    // Delete:1. Kunden försvinner & 2. Andra kunder blir inte borta
    [Fact]
    public void Delete_removes_customer_and_keeps_others()
    {
        // Arrange
        Store.Customers = new List<Customer>
    {
        new Customer { Id = 1, Name = "Anna", Email = "anna@example.test" },
        new Customer { Id = 2, Name = "Bo", Email = "bo@example.test" }
    };
       // Act
        _crmService.Delete(1);

        // Assert
        var remainingCustomer = Assert.Single(_crmService.GetAll());
        Assert.Equal(2, remainingCustomer.Id);
    }

    //Delete : . Ta bort ID som inte finns – vad händer?
    [Fact]
    public void Delete_does_nothing_when_customer_id_does_not_exist()
    {
        // Arrange
        Store.Customers = new List<Customer>
    {
        new Customer { Id = 1, Name = "Anna", Email = "anna@example.test" },
        new Customer { Id = 2, Name = "Bo", Email = "bo@example.test" }
    };
        // Act
        _crmService.Delete(99);

        // Assert
        Assert.Equal(2, _crmService.GetAll().Count);
        Assert.NotNull(_crmService.GetById(1));
        Assert.NotNull(_crmService.GetById(2));
    }

    // archive: Standard-kund: Status blir "Arkiverad"
    [Fact]
    public void Archive_sets_standard_customer_status_to_arkiverad()
    {
        // Arrange
        Store.Customers = new List<Customer>
    {
        new Customer { Id = 1, Type = "Standard", Status = "Active" }
    };

        // Act
        _crmService.Archive(1);

        // Assert
        var customer = _crmService.GetById(1);
        Assert.NotNull(customer);
        Assert.Equal("Arkiverad", customer.Status);
    }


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


    //lägt på steg 3-TDD red-green-refactor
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

    // GetById
    [Fact]
    public void GetById_returns_customer_with_matching_id()
    {
        // Arrange
        var anna = new Customer { Id = 1, Name = "Anna" };
        var bo = new Customer { Id = 2, Name = "Bo" };
        Store.Customers = new List<Customer> { anna, bo };
      

        // Act
        var result = _crmService.GetById(2);

        // Assert
        Assert.Same(bo, result);
    }

    [Fact]
    public void GetById_returns_null_when_id_does_not_exist()
    {
        // Arrange
        var anna = new Customer { Id = 1, Name = "Anna" };
        var bo = new Customer { Id = 2, Name = "Bo" };
        Store.Customers = new List<Customer> { anna, bo };
       

        // Act
        var result = _crmService.GetById(99);

        // Assert
        Assert.Null(result);
    }

    //Search   // TODO: Method search skriv ToLower efter Name vid refactoring
    [Fact]
    public void Search_returns_no_match_when_customer_name_has_different_casing()
    {
        // Arrange
        Store.Customers = new List<Customer>
    {
        new Customer { Name = "Anna", Company = "Exempel AB" }
    };
        
        // Act
        var result = _crmService.Search("ANNA");

        // Assert
        Assert.Empty(result);
    }
    //
    [Fact]
    public void Search_returns_empty_list_when_no_customer_matches()
    {
        // Arrange
        Store.Customers = new List<Customer>
    {
        new Customer { Name = "Anna", Company = "Exempel AB" },
        new Customer { Name = "Bo", Company = "Testbolaget" }
    };
    

        // Act
        var result = _crmService.Search("Cecilia");

        // Assert
        Assert.Empty(result);
    }
}
