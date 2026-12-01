using System.ComponentModel.DataAnnotations;
namespace SimpleNotes.Api.Models;

public record LoginRequest(
    [Required] string Username,
    [Required] string Password
);