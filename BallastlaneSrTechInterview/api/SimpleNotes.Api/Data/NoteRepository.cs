using Npgsql;
using SimpleNotes.Api.Models;

namespace SimpleNotes.Api.Data;

public class NoteRepository(NpgsqlDataSource db) : INoteRepository
{
    public async Task<Note> CreateAsync(string title, string? content, int ownerId)
    {
        await using var conn = await db.OpenConnectionAsync();
        await using var cmd = new NpgsqlCommand(
            """
        INSERT INTO notes (note_title, note_content, creation_date, owner_id)
        VALUES (@title, @content, COALESCE(@creationDate, CURRENT_TIMESTAMP), @ownerId)
        RETURNING id, note_title, note_content, creation_date, owner_id
        """, conn);

        cmd.Parameters.AddWithValue("title", title);
        cmd.Parameters.AddWithValue("content", (object?)content ?? DBNull.Value);
        cmd.Parameters.AddWithValue("creationDate", (object?)DateTime.UtcNow ?? DBNull.Value);
        cmd.Parameters.AddWithValue("ownerId", ownerId);

        await using var reader = await cmd.ExecuteReaderAsync();
        await reader.ReadAsync();

        return new Note(
            Id: reader.GetInt32(0),
            NoteTitle: reader.GetString(1),
            NoteContent: reader.IsDBNull(2) ? null : reader.GetString(2),
            CreationDate: reader.GetFieldValue<DateTimeOffset>(3),
            OwnerId: reader.GetInt32(4)
        );
    }

    public Task<bool> DeleteAsync(int id, int ownerId)
    {
        throw new NotImplementedException();
    }

    public async Task<List<Note>> GetAllByOwnerAsync(int ownerId)
    {
        await using var conn = await db.OpenConnectionAsync();
        await using var cmd = new NpgsqlCommand(
            """
            SELECT id, note_title, note_content, creation_date, owner_id
            FROM notes
            WHERE owner_id = @ownerId
            ORDER BY creation_date DESC
            """, conn);

        cmd.Parameters.AddWithValue("ownerId", ownerId);

        var notes = new List<Note>();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            notes.Add(new Note(
                Id: reader.GetInt32(0),
                NoteTitle: reader.GetString(1),
                NoteContent: reader.IsDBNull(2) ? null : reader.GetString(2),
                CreationDate: reader.GetFieldValue<DateTimeOffset>(3),
                OwnerId: reader.GetInt32(4)
            ));
        }

        return notes;
    }

    public async Task<Note?> GetByIdAsync(int id)
    {
        await using var conn = await db.OpenConnectionAsync();
        await using var cmd = new NpgsqlCommand(
            """
        SELECT id, note_title, note_content, creation_date, owner_id
        FROM notes
        WHERE id = @id
          AND creation_date >= CURRENT_DATE
        """, conn);

        cmd.Parameters.AddWithValue("id", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
            return null;

        return new Note(
            Id: reader.GetInt32(0),
            NoteTitle: reader.GetString(1),
            NoteContent: reader.IsDBNull(2) ? null : reader.GetString(2),
            CreationDate: reader.GetFieldValue<DateTimeOffset>(3),
            OwnerId: reader.GetInt32(4)
        );
    }

    public async Task<bool> UpdateAsync(int id, string title, string? content, int ownerId)
    {
        await using var conn = await db.OpenConnectionAsync();
        await using var cmd = new NpgsqlCommand(
            """
        UPDATE notes
        SET note_title = @title,
            note_content = @content,
            creation_date = COALESCE(@creationDate, creation_date)
        WHERE id = @id
          AND owner_id = @ownerId
        """, conn);

        cmd.Parameters.AddWithValue("id", id);
        cmd.Parameters.AddWithValue("title", title);
        cmd.Parameters.AddWithValue("content", (object?)content ?? DBNull.Value);
        cmd.Parameters.AddWithValue("ownerId", ownerId);

        var rowsAffected = await cmd.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }
}
