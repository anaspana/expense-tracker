using ExpenseTracker.Application.Common.Interfaces;
using Microsoft.IdentityModel.JsonWebTokens;

namespace ExpenseTracker.Api.Security;

public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;

    public CurrentUser(IHttpContextAccessor accessor) => _accessor = accessor;

    public int UserId
    {
        get
        {
            var value = _accessor.HttpContext?.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            return int.TryParse(value, out var id)
                ? id
                : throw new UnauthorizedAccessException("User is not authenticated.");
        }
    }
}
