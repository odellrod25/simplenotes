using System.Security.Claims;
using SimpleNotes.Api.Models;
using SimpleNotes.Api.Data;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace SimpleNotes.Api.Services;

public class AuthService(IUserRepository userRepo) : IAuthService
{

    public async Task<(User? User, ClaimsPrincipal? Principal)?> AuthenticateAsync(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return (null, null);

        var user = await userRepo.ValidateCredentialsAsync(username.Trim(), password);
        if (user is null)
            return null;

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.GivenName, user.Name)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        return (user, principal);
    }
}
