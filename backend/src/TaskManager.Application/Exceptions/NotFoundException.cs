namespace TaskManager.Application.Exceptions;

/// <summary>The requested resource does not exist or is not visible to the current user.</summary>
public sealed class NotFoundException : AppException
{
    public NotFoundException(string message)
        : base(message)
    {
    }

    public static NotFoundException For(string resource, object key) =>
        new($"{resource} with id '{key}' was not found.");
}
