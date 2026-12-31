namespace TaskManager.Tests.TestUtilities;

/// <summary>A <see cref="TimeProvider"/> that always returns the same instant.</summary>
public sealed class FixedTimeProvider : TimeProvider
{
    public static readonly DateTimeOffset DefaultNow = new(2027, 1, 1, 12, 0, 0, TimeSpan.Zero);

    private readonly DateTimeOffset _now;

    public FixedTimeProvider(DateTimeOffset? now = null)
    {
        _now = now ?? DefaultNow;
    }

    public DateTime UtcNow => _now.UtcDateTime;

    public override DateTimeOffset GetUtcNow() => _now;
}
