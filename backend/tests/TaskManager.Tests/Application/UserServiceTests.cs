using Moq;
using TaskManager.Application.Abstractions;
using TaskManager.Application.Exceptions;
using TaskManager.Application.Users;
using TaskManager.Tests.TestUtilities;

namespace TaskManager.Tests.Application;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _users = new();

    [Fact]
    public async Task GetByIdAsync_ExistingUser_ReturnsDto()
    {
        var user = TestData.User();
        _users.Setup(u => u.GetByIdAsync(user.Id, It.IsAny<CancellationToken>())).ReturnsAsync(user);

        var dto = await new UserService(_users.Object).GetByIdAsync(user.Id);

        Assert.Equal(user.Id, dto.Id);
        Assert.Equal(user.Email, dto.Email);
        Assert.Equal(user.Role, dto.Role);
    }

    [Fact]
    public async Task GetByIdAsync_MissingUser_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => new UserService(_users.Object).GetByIdAsync(Guid.NewGuid()));
    }
}
