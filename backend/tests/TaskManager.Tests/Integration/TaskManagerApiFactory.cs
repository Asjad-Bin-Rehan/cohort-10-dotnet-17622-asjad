using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Serilog.Core;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Tests.Integration;

/// <summary>
/// Runs the real API pipeline in memory against an in-memory SQLite database, with a log sink for assertions.
/// </summary>
public sealed class TaskManagerApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection;

    public TaskManagerApiFactory()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        // The schema must exist before the app starts, because start-up runs the database initializer.
        using var context = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options);
        context.Database.EnsureCreated();
    }

    public CollectingLogSink LogSink { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("Jwt:Key", new string('t', 64));
        builder.UseSetting("Database:ApplyMigrationsOnStartup", "false");
        builder.UseSetting("Seed:AdminEmail", string.Empty);
        builder.UseSetting("Seed:AdminPassword", string.Empty);

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));

            // Picked up by Serilog via ReadFrom.Services in Program.cs.
            services.AddSingleton<ILogEventSink>(LogSink);
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
