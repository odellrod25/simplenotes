using SimpleNotes.Api.Models;

namespace SimpleNotes.Api.Data;

public interface IUserRepository
{
    Task<User?> ValidateCredentialsAsync(string username, string password);
}