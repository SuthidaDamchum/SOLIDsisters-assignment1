using CrmApp;

namespace CrmApp.Tests;

// Karakteriseringstester: låser hur koden fungerar i dag, före refaktoreringen.

[Collection("Store")]
public class NotesCharacterizationTests
{
    private readonly CrmService _crmService = new();
    private readonly NoteService _noteService = new();

    public NotesCharacterizationTests()
    {
        // Körs före varje test: ger varje test en ny, tom Store.
        Store.Customers = new List<Customer>();
        Store.Notes = new List<Note>();
    }

    [Fact]
    public void AddNote_adds_one_note_to_the_list()
    {
        //arrange
        var newNote = new Note{ Text = "Ring kunden" };

        //act
        _noteService.AddNote(newNote);

        //assert
        Assert.Single(_noteService.GetNotes());
    }

    [Fact]
    public void DeleteNote_deletes_one_note_to_the_list()
    {
        //arrange
        var note = new Note { Text = "Ring kunden" };
        _noteService.AddNote(note);

        //act
        _noteService.DeleteNote(note.Id);

        //assert
        Assert.Empty(_noteService.GetNotes());
    }

    [Fact]
    public void GetTotalValue_returns_sum_of_all_deal_values()
    {
        //arrange
        var firstCustomer = new Customer { Email = "anna@example.test", DealValue = 1000.50 };
        var secondCustomer = new Customer { Email = "cecilia@example.test", DealValue = 5000.12 };
        _crmService.Add(firstCustomer);
        _crmService.Add(secondCustomer);

        //act
        var totalValue = _crmService.GetTotalValue();

        //assert
        Assert.Equal(6000.62, totalValue);
    }

    [Fact]
    public void GetTotalValue_with_no_customers_returns_zero()
    {
        //act
        var totalValue = _crmService.GetTotalValue();

        //assert
        Assert.Equal(0, totalValue);
    }

    [Fact]
    public void Stats_shows_count_and_average_for_each_status()
        {
        //arrange
        var firstCustomer = new Customer { Email = "anna@example.test", Status = "Active", DealValue = 1250.1 };
        var secondCustomer = new Customer { Email = "cecilia@example.test", Status = "Lead", DealValue = 5000 };
        var thirdCustomer = new Customer { Email ="david@example.test", Status = "Lost", DealValue = 300.50 };
        _crmService.Add(firstCustomer);
        _crmService.Add(secondCustomer);
        _crmService.Add(thirdCustomer);

        //act
        var result = _crmService.Stats();

        //assert
        Assert.Equal("Active: 1 st, snitt 1250,1\nLead: 1 st, snitt 5000\nLost: 1 st, snitt 300,5\n", result);
    }

    [Fact]
    public void ExportCsv_with_no_customers_returns_only_header()
    {
        //act
        var result = _crmService.ExportCsv();

        //assert
        Assert.Equal("id;namn;epost\n", result);
    }

    [Fact]
    public void ExportCsv_with_one_customer_returns_header_and_one_row()
    {
        //arrange
        var customer = new Customer { Name = "Anna", Email = "anna@example.test" };
        _crmService.Add(customer);

        //act
        var result = _crmService.ExportCsv();

        //assert
        Assert.Equal("id;namn;epost\n1;Anna;anna@example.test\n", result);
    }
}
