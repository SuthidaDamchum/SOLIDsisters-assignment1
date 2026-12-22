
namespace CrmApp.Tests;

[Collection("Store")]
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


    [Fact]
    public void CanBeArchived_returns_false_for_startup_customer()
    {
        // Arrange
        var customer = new StartupCustomer();

        // Act
        var result = customer.CanBeArchived;

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Archive_throws_when_trying_to_archive_startup_customer()
    {
        // Arrange
        Store.Customers = new List<Customer>
    {
        new StartupCustomer { Id = 1, Name = "TechStartup AB", Email = "info@tech.test" }
    };
        var service = new CrmService();

        // Act & Assert
        Assert.Throws<NotSupportedException>(() => service.Archive(1));
    }

    [Fact]
    public void Delete_customer_also_removes_customer_notes()
    {
        // Arrange
        Store.Customers = new List<Customer>();
        Store.Notes = new List<Note>();

        var service = new CrmService();
        var customer = new Customer { Name = "Bertil", Email = "bertil@best.test"};
        var otherCustomer = new Customer { Name = "Cecilia", Email = "cecilia@test.best" };

        service.Add(customer);
        service.Add(otherCustomer);

        var noteService = new NoteService();
        var note = new Note { Text = "Ring kunden", CustomerId = customer.Id };
        var otherNote = new Note { Text = "Endast e-post", CustomerId = otherCustomer.Id };

        noteService.AddNote(note);
        noteService.AddNote(otherNote);

        // Act
        service.Delete(customer.Id);

        // Assert
        Assert.DoesNotContain(note, noteService.GetNotes());
        Assert.Contains(otherNote, noteService.GetNotes());
    }

}
