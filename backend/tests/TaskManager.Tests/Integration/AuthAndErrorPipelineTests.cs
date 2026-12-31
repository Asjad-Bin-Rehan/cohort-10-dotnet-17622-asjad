using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Serilog.Events;
using TaskManager.Application.Abstractions;
using TaskManager.Application.Auth;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Tests.Integration;

public sealed class AuthAndErrorPipelineTests : IClassFixture<TaskManagerApiFactory>
{
    private readonly TaskManagerApiFactory _factory;
    private readonly HttpClient _client;

    public AuthAndErrorPipelineTests(TaskManagerApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_Then_GetMe_ReturnsProfile()
    {
        var register = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            fullName = "Integration User",
            email = "integration@example.com",
            password = "Passw0rd!",
        });
        Assert.Equal(HttpStatusCode.Created, register.StatusCode);
        var auth = await register.Content.ReadFromJsonAsync<AuthTokenResponse>();
        Assert.NotNull(auth);

        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/users/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);
        var me = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
        Assert.Contains("integration@example.com", await me.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task GetMe_WithoutToken_Returns401()
    {
        var response = await _client.GetAsync("/api/users/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task FailedLogin_Returns401ProblemDetails_AndRequestLogRecords401()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "nobody-" + Guid.NewGuid() + "@example.com",
            password = "WrongPassw0rd",
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("Invalid email or password.", problem?.Detail);

        var requestLog = Assert.Single(_factory.LogSink.Events, e =>
            e.Properties.TryGetValue("RequestPath", out var path) && path.ToString() == "\"/api/auth/login\""
            && e.MessageTemplate.Text.StartsWith("HTTP", StringComparison.Ordinal)
            && e.Properties["StatusCode"].ToString() == "401");
        Assert.NotEqual(LogEventLevel.Error, requestLog.Level);
    }

    [Fact]
    public async Task ErrorInAuthenticatedRequest_IsLoggedWithUserId()
    {
        // A valid token for a user that does not exist makes /api/users/me throw NotFoundException.
        var ghost = new User { Id = Guid.NewGuid(), FullName = "Ghost", Email = "ghost@example.com", Role = UserRole.User };
        var token = _factory.Services.GetRequiredService<ITokenService>().CreateToken(ghost);

        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/users/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.Token);
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains(_factory.LogSink.Events, e =>
            e.MessageTemplate.Text.StartsWith("Request {Method} {Path} failed", StringComparison.Ordinal)
            && e.Properties.TryGetValue("UserId", out var userId)
            && userId.ToString() == $"\"{ghost.Id}\"");
    }

    private sealed record AuthTokenResponse(string AccessToken);
}
