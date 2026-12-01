namespace SimpleNotes.Tests.Repositories;
using Api.Data;
using SimpleNotes.Tests.Fixtures;

public class UserRepositoryTest(PostgresFixture fixture) : IClassFixture<PostgresFixture>
{
    private readonly UserRepository _repo = new(fixture.DataSource);

    [Fact]
    public async Task ValidateCredentialsAsync_WithValidPassword_ReturnsUser()
    {
        // Act
        var user = await _repo.ValidateCredentialsAsync("odellr25@gmail.com", "123456");

        // Assert
        Assert.NotNull(user);
        Assert.Equal("odellr25@gmail.com", user.Username);
        Assert.Equal("Antony", user.Name);
    }
}
