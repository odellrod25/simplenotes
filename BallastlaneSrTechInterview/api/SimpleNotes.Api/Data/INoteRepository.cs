using SimpleNotes.Api.Models;

namespace SimpleNotes.Api.Data;

public interface INoteRepository
{
    Task<List<Note>> GetAllByOwnerAsync(int ownerId);
    Task<Note?> GetByIdAsync(int id);
    Task<Note> CreateAsync(string title, string? content, int ownerId);
    Task<bool> UpdateAsync(int id, string title, string? content, int ownerId);
    Task<bool> DeleteAsync(int id, int ownerId);
}