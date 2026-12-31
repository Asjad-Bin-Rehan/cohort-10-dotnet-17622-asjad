namespace TaskManager.Application.Exceptions;

/// <summary>Authentication failed (e.g. wrong email or password).</summary>
public sealed class UnauthorizedException : AppException
{
    public UnauthorizedException(string message)
        : base(message)
    {
    }
}
