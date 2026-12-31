using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using TaskManager.Domain.Enums;
using TaskManager.Infrastructure.Persistence;
using TaskManager.Infrastructure.Security;
using TaskManager.Tests.TestUtilities;

namespace TaskManager.Tests.Infrastructure;

public sealed class DatabaseInitializerTests : IDisposable
{
    private readonly SqliteTestDatabase _database = new();

    private DatabaseInitializer CreateSut(AppDbContext context, string? email, string? password = "Passw0rd!") => new(
        context,
        new IdentityPasswordHasher(),
        Options.Create(new SeedOptions { AdminEmail = email, AdminPassword = password }),
        new FixedTimeProvider(),
        NullLogger<DatabaseInitializer>.Instance);

    [Fact]
    public async Task InitializeAsync_NoAdmin_SeedsAdminWithNormalizedEmail()
    {
        await using (var context = _database.CreateContext())
        {
            await CreateSut(context, "  Admin@Example.com ").InitializeAsync(applyMigrations: false);
        }

        await using var readContext = _database.CreateContext();
        var admin = await readContext.Users.SingleAsync();
        Assert.Equal("admin@example.com", admin.Email);
        Assert.Equal(UserRole.Admin, admin.Role);
    }

    [Fact]
    public async Task InitializeAsync_SeedEmailUsedByRegularUser_SkipsWithoutFailingOrPromoting()
    {
        var existing = TestData.User("admin@example.com");
        await using (var context = _database.CreateContext())
        {
            context.Users.Add(existing);
            await context.SaveChangesAsync();
            await CreateSut(context, "admin@example.com").InitializeAsync(applyMigrations: false);
        }

        await using var readContext = _database.CreateContext();
        var user = await readContext.Users.SingleAsync();
        Assert.Equal(existing.Id, user.Id);
        Assert.Equal(UserRole.User, user.Role);
    }

    [Fact]
    public async Task InitializeAsync_SeedNotConfigured_DoesNothing()
    {
        await using var context = _database.CreateContext();

        await CreateSut(context, email: null, password: null).InitializeAsync(applyMigrations: false);

        Assert.False(await context.Users.AnyAsync());
    }

    public void Dispose() => _database.Dispose();
}
