using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Application.Users;

public sealed record UserDto(Guid Id, string FullName, string Email, UserRole Role, DateTime CreatedAtUtc)
{
    public static UserDto FromEntity(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        return new UserDto(user.Id, user.FullName, user.Email, user.Role, user.CreatedAtUtc);
    }
}
