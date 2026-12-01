using Npgsql;
using Xunit;

namespace SimpleNotes.Tests.Fixtures;

public class PostgresFixture : IAsyncLifetime
{
    private const string TestDbName = "simplenotes_test";

    private const string DevDatabase =
        "Host=localhost;Port=5432;Database=simplenotes;Username=arodriguez;Password=123456";

    // Connects to the isolated test database
    private const string TestConnString =
        $"Host=localhost;Port=5432;Database={TestDbName};Username=arodriguez;Password=test123";

    public NpgsqlDataSource DataSource { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await using (var adminConn = new NpgsqlConnection(DevDatabase))
        {
            await adminConn.OpenAsync();

            await using var dropCmd = new NpgsqlCommand(
                $"DROP DATABASE IF EXISTS {TestDbName} WITH (FORCE);", adminConn);
            await dropCmd.ExecuteNonQueryAsync();

            await using var createCmd = new NpgsqlCommand(
                $"CREATE DATABASE {TestDbName};", adminConn);
            await createCmd.ExecuteNonQueryAsync();
        }

        DataSource = NpgsqlDataSource.Create(TestConnString);

        await using var conn = await DataSource.OpenConnectionAsync();
        await using var setupCmd = new NpgsqlCommand(
            """
            CREATE EXTENSION IF NOT EXISTS pgcrypto;

            CREATE TABLE users (
                id SERIAL PRIMARY KEY,
                username VARCHAR(100) UNIQUE NOT NULL,
                name VARCHAR(50) NOT NULL,
                password_hash TEXT NOT NULL
            );

            CREATE TABLE notes (
                id SERIAL PRIMARY KEY,
                note_title VARCHAR(100) NOT NULL,
                note_content TEXT,
                creation_date TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
                owner_id INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE
            );

            INSERT INTO users (username, name, password_hash)
            VALUES ('odellr25@gmail.com', 'Antony', crypt('123456', gen_salt('bf')));

            INSERT INTO notes (note_title, note_content, owner_id) 
            VALUES ('Example Note', 'Note created from Database', 1);
            """, conn);

        await setupCmd.ExecuteNonQueryAsync();
    }

    public async Task DisposeAsync()
    {
        await DataSource.DisposeAsync();
        await using var adminConn = new NpgsqlConnection(DevDatabase);
        await adminConn.OpenAsync();
        await using var dropCmd = new NpgsqlCommand(
            $"DROP DATABASE IF EXISTS {TestDbName} WITH (FORCE);", adminConn);
        await dropCmd.ExecuteNonQueryAsync();
    }
}