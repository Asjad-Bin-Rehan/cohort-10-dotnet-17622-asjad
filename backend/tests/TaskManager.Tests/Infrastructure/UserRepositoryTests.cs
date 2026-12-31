using TaskManager.Application.Exceptions;
using TaskManager.Infrastructure.Repositories;
using TaskManager.Tests.TestUtilities;

namespace TaskManager.Tests.Infrastructure;

public sealed class UserRepositoryTests : IDisposable
{
    private readonly SqliteTestDatabase _database = new();

    [Fact]
    public async Task AddAsync_ThenGetByEmail_ReturnsUser()
    {
        var user = TestData.User("jane@example.com");
        await using (var context = _database.CreateContext())
        {
            await new UserRepository(context).AddAsync(user);
        }

        await using var readContext = _database.CreateContext();
        var repository = new UserRepository(readContext);

        var found = await repository.GetByEmailAsync("jane@example.com");
        Assert.NotNull(found);
        Assert.Equal(user.Id, found.Id);
        Assert.Equal(DateTimeKind.Utc, found.CreatedAtUtc.Kind);
        Assert.True(await repository.EmailExistsAsync("jane@example.com"));
        Assert.False(await repository.EmailExistsAsync("other@example.com"));
    }

    [Fact]
    public async Task AddAsync_DuplicateEmail_ThrowsConflict()
    {
        await using var context = _database.CreateContext();
        var repository = new UserRepository(context);
        await repository.AddAsync(TestData.User("dup@example.com"));

        await using var secondContext = _database.CreateContext();
        await Assert.ThrowsAsync<ConflictException>(
            () => new UserRepository(secondContext).AddAsync(TestData.User("dup@example.com")));
    }

    [Fact]
    public async Task ListAsync_ReturnsUsersOrderedByName()
    {
        await using (var context = _database.CreateContext())
        {
            var repository = new UserRepository(context);
            await repository.AddAsync(TestData.User("b@example.com", fullName: "Zed"));
            await repository.AddAsync(TestData.User("a@example.com", fullName: "Amy"));
        }

        await using var readContext = _database.CreateContext();
        var users = await new UserRepository(readContext).ListAsync();

        Assert.Equal(new[] { "Amy", "Zed" }, users.Select(u => u.FullName));
    }

    public void Dispose() => _database.Dispose();
}
