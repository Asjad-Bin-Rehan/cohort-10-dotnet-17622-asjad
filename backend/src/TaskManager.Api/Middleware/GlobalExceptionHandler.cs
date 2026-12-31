using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Exceptions;

namespace TaskManager.Api.Middleware;

/// <summary>
/// Converts every unhandled exception into an RFC 7807 problem response and logs it.
/// Expected application errors keep their message; unexpected errors return a generic message.
/// </summary>
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private const string GenericErrorMessage = "An unexpected error occurred. Please try again later.";

    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<GlobalExceptionHandler> logger)
    {
        _problemDetailsService = problemDetailsService ?? throw new ArgumentNullException(nameof(problemDetailsService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        ArgumentNullException.ThrowIfNull(exception);

        var (statusCode, title) = Map(exception, httpContext);
        var request = httpContext.Request;

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Unhandled exception while processing {Method} {Path}", request.Method, request.Path);
        }
        else
        {
            _logger.LogWarning(
                "Request {Method} {Path} failed with {StatusCode}: {ErrorMessage}",
                request.Method,
                request.Path,
                statusCode,
                exception.Message);
        }

        var problem = exception is ValidationException validation
            ? new ValidationProblemDetails(validation.Errors.ToDictionary(e => e.Key, e => e.Value))
            : new ProblemDetails();

        problem.Status = statusCode;
        problem.Title = title;
        problem.Detail = exception is AppException or BadHttpRequestException ? exception.Message : GenericErrorMessage;

        httpContext.Response.StatusCode = statusCode;
        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception,
        });
    }

    private static (int StatusCode, string Title) Map(Exception exception, HttpContext httpContext) => exception switch
    {
        ValidationException => (StatusCodes.Status400BadRequest, "Validation failed"),
        BadHttpRequestException bad => (bad.StatusCode, "Bad request"),
        UnauthorizedException => (StatusCodes.Status401Unauthorized, "Unauthorized"),
        ForbiddenException => (StatusCodes.Status403Forbidden, "Forbidden"),
        NotFoundException => (StatusCodes.Status404NotFound, "Not found"),
        ConflictException => (StatusCodes.Status409Conflict, "Conflict"),
        OperationCanceledException when httpContext.RequestAborted.IsCancellationRequested =>
            (StatusCodes.Status499ClientClosedRequest, "Request cancelled"),
        _ => (StatusCodes.Status500InternalServerError, "Server error"),
    };
}
