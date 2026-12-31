using System.Collections.Concurrent;
using Serilog.Core;
using Serilog.Events;

namespace TaskManager.Tests.Integration;

/// <summary>Captures Serilog events so tests can assert on what the API logged.</summary>
public sealed class CollectingLogSink : ILogEventSink
{
    private readonly ConcurrentQueue<LogEvent> _events = new();

    public IReadOnlyCollection<LogEvent> Events => _events.ToArray();

    public void Emit(LogEvent logEvent) => _events.Enqueue(logEvent);
}
