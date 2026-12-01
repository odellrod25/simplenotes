using SimpleNotes.Api.Models;

namespace SimpleNotes.Api.Services;

public interface INoteService
{
    Task<List<Note>> GetAllByOwnerAsync(int ownerId);
    Task<Note?> GetByIdAsync(int id);
    Task<Note> CreateAsync(CreateNoteRequest request, int ownerId);
    Task<bool> UpdateAsync(int id, UpdateNoteRequest request, int ownerId);
    Task<bool> DeleteAsync(int id, int ownerId);
}