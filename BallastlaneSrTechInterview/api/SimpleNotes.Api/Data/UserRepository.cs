using Npgsql;
using SimpleNotes.Api.Models;

namespace SimpleNotes.Api.Data;

public class UserRepository(NpgsqlDataSource db) : IUserRepository
{
    public async Task<User?> ValidateCredentialsAsync(string username, string password)
    {
        await using var conn = await db.OpenConnectionAsync();
        await using var cmd = new NpgsqlCommand(
            """
            SELECT id, username, name
            FROM users
            WHERE username = @username
              AND password_hash = crypt(@password, password_hash)
            """, conn);

        cmd.Parameters.AddWithValue("username", username);
        cmd.Parameters.AddWithValue("password", password);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
            return null;

        return new User(
            Id: reader.GetInt32(0),
            Username: reader.GetString(1),
            Name: reader.GetString(2)
        );
    }
}
