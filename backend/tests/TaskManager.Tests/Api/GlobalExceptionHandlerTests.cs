using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using TaskManager.Api.Middleware;
using TaskManager.Application.Exceptions;

namespace TaskManager.Tests.Api;

public class GlobalExceptionHandlerTests
{
    private readonly Mock<IProblemDetailsService> _problemDetails = new();
    private ProblemDetailsContext? _written;

    public GlobalExceptionHandlerTests()
    {
        _problemDetails.Setup(p => p.TryWriteAsync(It.IsAny<ProblemDetailsContext>()))
            .Callback<ProblemDetailsContext>(context => _written = context)
            .ReturnsAsync(true);
    }

    public static TheoryData<Exception, int> ExpectedStatusCodes => new()
    {
        { new NotFoundException("missing"), StatusCodes.Status404NotFound },
        { new ConflictException("duplicate"), StatusCodes.Status409Conflict },
        { new ForbiddenException("nope"), StatusCodes.Status403Forbidden },
        { new UnauthorizedException("who?"), StatusCodes.Status401Unauthorized },
        { new ValidationException("Title", "Required"), StatusCodes.Status400BadRequest },
    };

    [Theory]
    [MemberData(nameof(ExpectedStatusCodes))]
    public async Task TryHandleAsync_AppException_MapsStatusCodeAndKeepsMessage(Exception exception, int expectedStatus)
    {
        var httpContext = new DefaultHttpContext();

        var handled = await CreateSut().TryHandleAsync(httpContext, exception, CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(expectedStatus, httpContext.Response.StatusCode);
        Assert.NotNull(_written);
        Assert.Equal(expectedStatus, _written.ProblemDetails.Status);
        Assert.Equal(exception.Message, _written.ProblemDetails.Detail);
    }

    [Fact]
    public async Task TryHandleAsync_ValidationException_IncludesFieldErrors()
    {
        await CreateSut().TryHandleAsync(new DefaultHttpContext(), new ValidationException("Title", "Required"), CancellationToken.None);

        var problem = Assert.IsType<ValidationProblemDetails>(_written?.ProblemDetails);
        Assert.Equal(new[] { "Required" }, problem.Errors["Title"]);
    }

    [Fact]
    public async Task TryHandleAsync_UnexpectedException_Returns500WithoutLeakingDetails()
    {
        var httpContext = new DefaultHttpContext();

        await CreateSut().TryHandleAsync(httpContext, new InvalidOperationException("db password is hunter2"), CancellationToken.None);

        Assert.Equal(StatusCodes.Status500InternalServerError, httpContext.Response.StatusCode);
        Assert.NotNull(_written);
        Assert.DoesNotContain("hunter2", _written.ProblemDetails.Detail);
    }

    private GlobalExceptionHandler CreateSut() =>
        new(_problemDetails.Object, NullLogger<GlobalExceptionHandler>.Instance);
}
