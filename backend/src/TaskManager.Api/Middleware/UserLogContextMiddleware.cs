using Serilog.Context;
using TaskManager.Application.Common;

namespace TaskManager.Api.Middleware;

/// <summary>Adds the authenticated user's id to every log event written during the request.</summary>
public sealed class UserLogContextMiddleware
{
    private readonly RequestDelegate _next;

    public UserLogContextMiddleware(RequestDelegate next)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
    }

    public async Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var userId = context.User.FindFirst(AppClaimTypes.UserId)?.Value ?? "anonymous";
        using (LogContext.PushProperty("UserId", userId))
        {
            await _next(context);
        }
    }
}
