using TaskManager.Application.Abstractions;
using TaskManager.Application.Exceptions;

namespace TaskManager.Application.Users;

public sealed class UserService : IUserService
{
    private readonly IUserRepository _users;

    public UserService(IUserRepository users)
    {
        _users = users ?? throw new ArgumentNullException(nameof(users));
    }

    public async Task<UserDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByIdAsync(id, cancellationToken)
            ?? throw NotFoundException.For("User", id);

        return UserDto.FromEntity(user);
    }
}
