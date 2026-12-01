using SimpleNotes.Api.Data;
using SimpleNotes.Api.Models;

namespace SimpleNotes.Api.Services;

public class NoteService(INoteRepository noteRepository) : INoteService
{
    public async Task<Note> CreateAsync(CreateNoteRequest request, int ownerId)
    {
        return await noteRepository.CreateAsync(
           title: request.NoteTitle.Trim(),
           content: request.NoteContent?.Trim(),
           ownerId: ownerId
       );
    }

    public async Task<bool> DeleteAsync(int id, int ownerId)
    {
        return await noteRepository.DeleteAsync(id, ownerId);
    }

    public async Task<List<Note>> GetAllByOwnerAsync(int ownerId)
    {
        return await noteRepository.GetAllByOwnerAsync(ownerId);
    }

    public async Task<Note?> GetByIdAsync(int id)
    {
        return await noteRepository.GetByIdAsync(id);
    }

    public async Task<bool> UpdateAsync(int id, UpdateNoteRequest request, int ownerId)
    {
        return await noteRepository.UpdateAsync(
        id: id,
        title: request.NoteTitle.Trim(),
        content: request.NoteContent?.Trim(),
        ownerId: ownerId
    );
    }
}
