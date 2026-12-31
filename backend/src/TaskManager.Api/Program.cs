using Serilog;
using TaskManager.Api.Extensions;
using TaskManager.Api.Middleware;
using TaskManager.Application;
using TaskManager.Application.Common;
using TaskManager.Infrastructure;
using TaskManager.Infrastructure.Persistence;

// Bootstrap logger captures start-up errors before configuration is loaded.
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Machine-local, git-ignored settings (JWT key, admin seed, local DB path).
    // Environment variables are re-added so they still take precedence.
    builder.Configuration
        .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true)
        .AddEnvironmentVariables();

    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

    builder.Services
        .AddApplication()
        .AddInfrastructure(builder.Configuration)
        .AddApiServices(builder.Configuration);

    var app = builder.Build();

    // Outer handler: fallback for failures in early middleware (e.g. authentication).
    app.UseExceptionHandler();
    app.UseSerilogRequestLogging(options => options.EnrichDiagnosticContext = (diagnostics, httpContext) =>
        diagnostics.Set("UserId", httpContext.User.FindFirst(AppClaimTypes.UserId)?.Value ?? "anonymous"));

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi().AllowAnonymous();
    }
    else
    {
        app.UseHsts();
        app.UseHttpsRedirection();
    }

    app.UseCors(ServiceCollectionExtensions.CorsPolicyName);
    app.UseAuthentication();
    app.UseMiddleware<UserLogContextMiddleware>();

    // Inner handler: turns application errors into responses *inside* the request-logging and user-context
    // scopes, so request logs record the real status code (e.g. 401, not 500) and error logs keep the UserId.
    app.UseExceptionHandler();
    app.UseAuthorization();
    app.MapControllers();

    await using (var scope = app.Services.CreateAsyncScope())
    {
        var initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
        await initializer.InitializeAsync(app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"));
    }

    Log.Information("TaskManager API starting");
    await app.RunAsync();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    // HostAbortedException is thrown on purpose by EF Core design-time tools; it is not a failure.
    Log.Fatal(ex, "TaskManager API terminated unexpectedly");
    throw;
}
finally
{
    await Log.CloseAndFlushAsync();
}

/// <summary>Exposed for integration testing (WebApplicationFactory).</summary>
public partial class Program;
