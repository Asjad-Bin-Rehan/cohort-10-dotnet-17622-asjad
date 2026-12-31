using Microsoft.AspNetCore.Mvc;
using Moq;
using TaskManager.Api.Controllers;
using TaskManager.Application.Auth;
using TaskManager.Application.Users;
using TaskManager.Domain.Enums;

namespace TaskManager.Tests.Api;

public class AuthControllerTests
{
    private static readonly AuthResponse Response = new(
        "token",
        DateTime.UtcNow.AddHours(1),
        new UserDto(Guid.NewGuid(), "Jane", "jane@example.com", UserRole.User, DateTime.UtcNow));

    private readonly Mock<IAuthService> _auth = new();

    [Fact]
    public async Task Register_ReturnsCreatedWithToken()
    {
        var request = new RegisterRequest { FullName = "Jane", Email = "jane@example.com", Password = "Passw0rd!" };
        _auth.Setup(a => a.RegisterAsync(request, It.IsAny<CancellationToken>())).ReturnsAsync(Response);

        var result = await new AuthController(_auth.Object).Register(request, CancellationToken.None);

        var created = Assert.IsType<CreatedResult>(result.Result);
        Assert.Same(Response, created.Value);
    }

    [Fact]
    public async Task Login_ReturnsOkWithToken()
    {
        var request = new LoginRequest { Email = "jane@example.com", Password = "Passw0rd!" };
        _auth.Setup(a => a.LoginAsync(request, It.IsAny<CancellationToken>())).ReturnsAsync(Response);

        var result = await new AuthController(_auth.Object).Login(request, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(Response, ok.Value);
    }
}
