using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TaskManager.Application.Abstractions;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Infrastructure.Persistence;

/// <summary>Applies pending migrations and seeds the initial admin account.</summary>
public sealed class DatabaseInitializer
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly SeedOptions _seed;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<DatabaseInitializer> _logger;

    public DatabaseInitializer(
        AppDbContext db,
        IPasswordHasher passwordHasher,
        IOptions<SeedOptions> seed,
        TimeProvider timeProvider,
        ILogger<DatabaseInitializer> logger)
    {
        ArgumentNullException.ThrowIfNull(seed);
        _db = db ?? throw new ArgumentNullException(nameof(db));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _seed = seed.Value ?? new SeedOptions();
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task InitializeAsync(bool applyMigrations, CancellationToken cancellationToken = default)
    {
        if (applyMigrations)
        {
            _logger.LogInformation("Applying database migrations");
            await _db.Database.MigrateAsync(cancellationToken);
        }

        await SeedAdminAsync(cancellationToken);
    }

    private async Task SeedAdminAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_seed.AdminEmail) || string.IsNullOrWhiteSpace(_seed.AdminPassword))
        {
            _logger.LogInformation("Seed:AdminEmail / Seed:AdminPassword not configured; skipping admin seeding");
            return;
        }

        if (await _db.Users.AnyAsync(u => u.Role == UserRole.Admin, cancellationToken))
        {
            return;
        }

        var admin = new User
        {
            Id = Guid.NewGuid(),
            FullName = _seed.AdminFullName,
            Email = _seed.AdminEmail.Trim().ToLowerInvariant(),
            Role = UserRole.Admin,
            CreatedAtUtc = _timeProvider.GetUtcNow().UtcDateTime,
        };
        admin.PasswordHash = _passwordHasher.Hash(_seed.AdminPassword);

        await _db.Users.AddAsync(admin, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Seeded initial admin user {UserId}", admin.Id);
    }
}
