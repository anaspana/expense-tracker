using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Auth;

public interface ITokenService
{
    AuthResponse CreateAccessToken(User user);
}
