using System.Security.Claims;
using SimpleNotes.Api.Models;

namespace SimpleNotes.Api.Services;

public interface IAuthService
{
    Task<(User? User, ClaimsPrincipal? Principal)?> AuthenticateAsync(string username, string password);
}

