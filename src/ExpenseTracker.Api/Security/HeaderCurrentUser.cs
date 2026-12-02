using ExpenseTracker.Application.Common.Interfaces;

namespace ExpenseTracker.Api.Security;

// TEMPORARY: replaced by a JWT-based implementation in Phase 4.
public class HeaderCurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;

    public HeaderCurrentUser(IHttpContextAccessor accessor) => _accessor = accessor;

    public int UserId
    {
        get
        {
            var header = _accessor.HttpContext?.Request.Headers["X-User-Id"].ToString();
            return int.TryParse(header, out var id)
                ? id
                : throw new UnauthorizedAccessException("Missing or invalid X-User-Id header.");
        }
    }
}