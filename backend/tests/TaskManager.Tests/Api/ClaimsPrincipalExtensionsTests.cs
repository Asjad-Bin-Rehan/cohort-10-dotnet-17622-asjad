using System.Security.Claims;
using TaskManager.Api.Extensions;
using TaskManager.Application.Common;
using TaskManager.Application.Exceptions;
using TaskManager.Domain.Enums;

namespace TaskManager.Tests.Api;

public class ClaimsPrincipalExtensionsTests
{
    [Fact]
    public void GetCurrentUser_ValidClaims_ReturnsIdAndRole()
    {
        var id = Guid.NewGuid();
        var principal = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(AppClaimTypes.UserId, id.ToString()),
            new Claim(AppClaimTypes.Role, "Admin"),
        }));

        var user = principal.GetCurrentUser();

        Assert.Equal(id, user.Id);
        Assert.Equal(UserRole.Admin, user.Role);
        Assert.True(user.IsAdmin);
    }

    [Fact]
    public void GetCurrentUser_MissingClaims_ThrowsUnauthorized()
    {
        Assert.Throws<UnauthorizedException>(() => new ClaimsPrincipal(new ClaimsIdentity()).GetCurrentUser());
    }
}
