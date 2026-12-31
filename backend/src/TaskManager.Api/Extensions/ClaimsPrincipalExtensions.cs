using System.Security.Claims;
using TaskManager.Application.Common;
using TaskManager.Application.Exceptions;
using TaskManager.Domain.Enums;

namespace TaskManager.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>Reads the user id and role from the validated JWT.</summary>
    /// <exception cref="UnauthorizedException">The token does not contain valid user claims.</exception>
    public static CurrentUser GetCurrentUser(this ClaimsPrincipal principal)
    {
        ArgumentNullException.ThrowIfNull(principal);

        var idValue = principal.FindFirstValue(AppClaimTypes.UserId);
        var roleValue = principal.FindFirstValue(AppClaimTypes.Role);

        if (!Guid.TryParse(idValue, out var userId) ||
            !Enum.TryParse<UserRole>(roleValue, ignoreCase: false, out var role))
        {
            throw new UnauthorizedException("The access token is missing required user claims.");
        }

        return new CurrentUser(userId, role);
    }
}
