using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using TaskManager.Application.Abstractions;
using TaskManager.Application.Auth;
using TaskManager.Application.Exceptions;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Tests.TestUtilities;

namespace TaskManager.Tests.Application;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<ITokenService> _tokens = new();
    private readonly FixedTimeProvider _time = new();
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _tokens.Setup(t => t.CreateToken(It.IsAny<User>()))
            .Returns(new AccessToken("jwt-token", _time.UtcNow.AddHours(1)));
        _hasher.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed");
        _sut = new AuthService(_users.Object, _hasher.Object, _tokens.Object, _time, NullLogger<AuthService>.Instance);
    }

    [Fact]
    public async Task RegisterAsync_NewEmail_CreatesUserWithUserRoleAndReturnsToken()
    {
        User? saved = null;
        _users.Setup(u => u.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Callback<User, CancellationToken>((user, _) => saved = user)
            .Returns(Task.CompletedTask);

        var response = await _sut.RegisterAsync(new RegisterRequest
        {
            FullName = "  Jane Doe ",
            Email = "  Jane@Example.COM ",
            Password = "Passw0rd!",
        });

        Assert.NotNull(saved);
        Assert.Equal("jane@example.com", saved.Email);
        Assert.Equal("Jane Doe", saved.FullName);
        Assert.Equal(UserRole.User, saved.Role);
        Assert.Equal("hashed", saved.PasswordHash);
        Assert.Equal(_time.UtcNow, saved.CreatedAtUtc);
        Assert.Equal("jwt-token", response.AccessToken);
        Assert.Equal(saved.Id, response.User.Id);
    }

    [Fact]
    public async Task RegisterAsync_ExistingEmail_ThrowsConflict()
    {
        _users.Setup(u => u.EmailExistsAsync("jane@example.com", It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var request = new RegisterRequest { FullName = "Jane", Email = "Jane@example.com", Password = "Passw0rd!" };

        await Assert.ThrowsAsync<ConflictException>(() => _sut.RegisterAsync(request));
        _users.Verify(u => u.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsToken()
    {
        var user = TestData.User("jane@example.com");
        _users.Setup(u => u.GetByEmailAsync("jane@example.com", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _hasher.Setup(h => h.Verify(user.PasswordHash, "Passw0rd!")).Returns(true);

        var response = await _sut.LoginAsync(new LoginRequest { Email = " JANE@example.com", Password = "Passw0rd!" });

        Assert.Equal("jwt-token", response.AccessToken);
        Assert.Equal(user.Id, response.User.Id);
    }

    [Fact]
    public async Task LoginAsync_WrongPassword_ThrowsUnauthorized()
    {
        var user = TestData.User("jane@example.com");
        _users.Setup(u => u.GetByEmailAsync("jane@example.com", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _hasher.Setup(h => h.Verify(user.PasswordHash, It.IsAny<string>())).Returns(false);

        var ex = await Assert.ThrowsAsync<UnauthorizedException>(
            () => _sut.LoginAsync(new LoginRequest { Email = "jane@example.com", Password = "wrong" }));
        Assert.Equal("Invalid email or password.", ex.Message);
    }

    [Fact]
    public async Task LoginAsync_UnknownEmail_ThrowsUnauthorizedWithSameMessage()
    {
        var ex = await Assert.ThrowsAsync<UnauthorizedException>(
            () => _sut.LoginAsync(new LoginRequest { Email = "nobody@example.com", Password = "whatever1" }));
        Assert.Equal("Invalid email or password.", ex.Message);
    }

    [Theory]
    [InlineData(" a ")]
    [InlineData("    ")]
    public async Task RegisterAsync_NameTooShortAfterTrimming_ThrowsValidation(string fullName)
    {
        var request = new RegisterRequest { FullName = fullName, Email = "jane@example.com", Password = "Passw0rd!" };

        var ex = await Assert.ThrowsAsync<ValidationException>(() => _sut.RegisterAsync(request));

        Assert.Contains(nameof(RegisterRequest.FullName), ex.Errors.Keys);
        _users.Verify(u => u.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_NullRequest_ThrowsArgumentNull()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sut.RegisterAsync(null!));
    }
}
