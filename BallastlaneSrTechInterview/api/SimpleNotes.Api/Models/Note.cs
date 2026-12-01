using System.ComponentModel.DataAnnotations;

namespace SimpleNotes.Api.Models;

public record Note(
    int Id,
    string NoteTitle,
    string? NoteContent,
    DateTimeOffset CreationDate,
    int OwnerId
);

public record CreateNoteRequest(
    [Required]
    [MaxLength(100)]
    string NoteTitle,

    string? NoteContent,

    DateTimeOffset? CreationDate = null
);

public record UpdateNoteRequest(
    [Required]
    [MaxLength(100)]
    string NoteTitle,

    string? NoteContent,

    DateTimeOffset? CreationDate = null
);