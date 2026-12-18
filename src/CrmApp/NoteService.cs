using CrmApp.Components;
namespace CrmApp;

public  class NoteService : INoteService
{
    public List<Note> GetNotes() => Store.Notes;

    public void AddNote(Note n)
    {
        n.Id = Store.Notes.Count + 1;
        Store.Notes.Add(n);
    }
    public void DeleteNote(int id)
    {
        Store.Notes.RemoveAll(n => n.Id == id);
    }
}
