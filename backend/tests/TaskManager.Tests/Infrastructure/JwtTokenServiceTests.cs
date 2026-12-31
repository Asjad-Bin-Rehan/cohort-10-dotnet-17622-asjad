using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using TaskManager.Application.Common;
using TaskManager.Domain.Enums;
using TaskManager.Infrastructure.Security;
using TaskManager.Tests.TestUtilities;

namespace TaskManager.Tests.Infrastructure;

public class JwtTokenServiceTests
{
    private static readonly JwtOptions Options = new()
    {
        Issuer = "test-issuer",
        Audience = "test-audience",
        Key = new string('k', 64),
        ExpiryMinutes = 30,
    };

    [Fact]
    public void CreateToken_ContainsUserClaimsAndExpiry()
    {
        var time = new FixedTimeProvider();
        var sut = new JwtTokenService(Microsoft.Extensions.Options.Options.Create(Options), time);
        var user = TestData.User("admin@example.com", UserRole.Admin, "Admin Person");

        var result = sut.CreateToken(user);

        var token = new JsonWebToken(result.Token);
        Assert.Equal(user.Id.ToString(), token.GetClaim(AppClaimTypes.UserId).Value);
        Assert.Equal("admin@example.com", token.GetClaim(AppClaimTypes.Email).Value);
        Assert.Equal("Admin Person", token.GetClaim(AppClaimTypes.Name).Value);
        Assert.Equal("Admin", token.GetClaim(AppClaimTypes.Role).Value);
        Assert.Equal("test-issuer", token.Issuer);
        Assert.Contains("test-audience", token.Audiences);
        Assert.Equal(time.UtcNow.AddMinutes(30), result.ExpiresAtUtc);
    }

    [Fact]
    public void CreateToken_NullUser_Throws()
    {
        var sut = new JwtTokenService(Microsoft.Extensions.Options.Options.Create(Options), new FixedTimeProvider());
        Assert.Throws<ArgumentNullException>(() => sut.CreateToken(null!));
    }
}
