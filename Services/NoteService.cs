using Microsoft.EntityFrameworkCore;
using CSC_Notes_App.Data;
using CSC_Notes_App.Models;

namespace CSC_Notes_App.Services
{
    public class NoteService : INoteService
    {
        private readonly ApplicationDbContext _db;
        public NoteService(ApplicationDbContext db) => _db = db;

        public async Task<List<Note>> GetAllNotesAsync() =>
            await _db.Notes.OrderByDescending(n => n.UpdatedAt ?? n.CreatedAt).ToListAsync();

        public async Task<Note?> GetNoteAsync(int id) => await _db.Notes.FindAsync(id);

        public async Task<Note> CreateNoteAsync(Note note)
        {
            note.CreatedAt = DateTime.UtcNow;
            _db.Notes.Add(note);
            await _db.SaveChangesAsync();
            return note;
        }

        public async Task UpdateNoteAsync(Note note)
        {
            note.UpdatedAt = DateTime.UtcNow;
            _db.Notes.Update(note);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteNoteAsync(int id)
        {
            var note = await _db.Notes.FindAsync(id);
            if (note != null)
            {
                _db.Notes.Remove(note);
                await _db.SaveChangesAsync();
            }
        }
    }
}
