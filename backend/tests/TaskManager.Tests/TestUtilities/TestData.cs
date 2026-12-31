using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Tests.TestUtilities;

public static class TestData
{
    public static User User(string email = "user@example.com", UserRole role = UserRole.User, string fullName = "Test User") => new()
    {
        Id = Guid.NewGuid(),
        FullName = fullName,
        Email = email,
        PasswordHash = "hash",
        Role = role,
        CreatedAtUtc = FixedTimeProvider.DefaultNow.UtcDateTime,
    };
}
