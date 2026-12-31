namespace TaskManager.Application.Exceptions;

/// <summary>The request conflicts with the current state (e.g. duplicate email).</summary>
public sealed class ConflictException : AppException
{
    public ConflictException(string message)
        : base(message)
    {
    }
}
