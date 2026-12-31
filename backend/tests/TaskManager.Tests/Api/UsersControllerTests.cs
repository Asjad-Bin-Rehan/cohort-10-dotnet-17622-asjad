using Microsoft.AspNetCore.Mvc;
using Moq;
using TaskManager.Api.Controllers;
using TaskManager.Application.Users;
using TaskManager.Domain.Enums;

namespace TaskManager.Tests.Api;

public class UsersControllerTests
{
    private readonly Mock<IUserService> _users = new();

    [Fact]
    public async Task GetMe_ReturnsProfileOfCurrentUser()
    {
        var userId = Guid.NewGuid();
        var dto = new UserDto(userId, "Jane", "jane@example.com", UserRole.User, DateTime.UtcNow);
        _users.Setup(u => u.GetByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(dto);

        var controller = new UsersController(_users.Object).WithUser(userId);
        var result = await controller.GetMe(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(dto, ok.Value);
    }
}
