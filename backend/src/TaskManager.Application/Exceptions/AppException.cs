namespace TaskManager.Application.Exceptions;

/// <summary>
/// Base type for expected, user-facing errors. The API layer maps each subtype to an HTTP status code;
/// the message is safe to show to the client.
/// </summary>
public abstract class AppException : Exception
{
    protected AppException(string message)
        : base(message)
    {
    }
}
