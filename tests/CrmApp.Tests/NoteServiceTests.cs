using CrmApp;
namespace CrmApp.Tests;

    [Collection("Store")]
    public class NoteServiceTests
    {
        public NoteServiceTests()
        {
            Store.Notes = new List<Note>();
        }

        [Fact]
        public void AddNote_adds_one_note_to_the_list()
        {
            // Arrange
            var noteService = new NoteService();
            var note = new Note { Text = "Ring kunden" };

            // Act
            noteService.AddNote(note);

            // Assert
            Assert.Single(noteService.GetNotes());
        }

        [Fact]
        public void DeleteNote_removes_the_note_from_the_list()
        {
            // Arrange
            var noteService = new NoteService();
            var note = new Note { Text = "Ring kunden" };
            noteService.AddNote(note);

            // Act
            noteService.DeleteNote(note.Id);

            // Assert
            Assert.Empty(noteService.GetNotes());
        }
    }
