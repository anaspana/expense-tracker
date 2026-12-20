using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Application.Auth;

public record RegisterRequest(
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(100, MinimumLength = 8)] string Password);

public record LoginRequest(
    [Required] string Email,
    [Required] string Password);

public record UserDto(int Id, string Email);

public record AuthResponse(string AccessToken, DateTime ExpiresAt);
