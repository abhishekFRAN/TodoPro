using System.Security.Claims;

namespace TodoPro.Api.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpcontextAccessor;
    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpcontextAccessor = httpContextAccessor;
    }
    public string UserId
    {
        get
        {
            var userId = _httpcontextAccessor.HttpContext?
            .User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new UnauthorizedAccessException(
                    "Authenticated user ID was not found."
                );
            }
            return userId;
        }
    }
}