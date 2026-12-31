namespace TaskManager.Application.Exceptions;

/// <summary>The current user is authenticated but not allowed to perform the operation.</summary>
public sealed class ForbiddenException : AppException
{
    public ForbiddenException(string message)
        : base(message)
    {
    }
}
