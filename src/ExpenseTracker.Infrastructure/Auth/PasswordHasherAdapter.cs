using ExpenseTracker.Application.Auth;
using Microsoft.AspNetCore.Identity;

namespace ExpenseTracker.Infrastructure.Auth;

public class PasswordHasherAdapter : IPasswordHasher
{
    private static readonly object Dummy = new();
    private readonly PasswordHasher<object> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword(Dummy, password);

    public bool Verify(string hash, string password)
        => _hasher.VerifyHashedPassword(Dummy, hash, password) != PasswordVerificationResult.Failed;
}
