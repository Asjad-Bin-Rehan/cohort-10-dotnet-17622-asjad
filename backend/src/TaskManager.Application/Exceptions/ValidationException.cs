namespace TaskManager.Application.Exceptions;

/// <summary>Business-rule validation failed. <see cref="Errors"/> maps field names to messages.</summary>
public sealed class ValidationException : AppException
{
    public ValidationException(string field, string message)
        : this(new Dictionary<string, string[]> { [field] = new[] { message } })
    {
    }

    public ValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        ArgumentNullException.ThrowIfNull(errors);
        Errors = errors;
    }

    public IReadOnlyDictionary<string, string[]> Errors { get; }
}
