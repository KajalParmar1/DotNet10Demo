using System;
using System.Collections.Generic;
using System.Threading;

namespace Dotnet10FeatureWorkshop;

public record LogRequest(string Level, string Message);

// New log entry model using a primary constructor and collection expressions.
public class LogEntry(int Id, DateTimeOffset Timestamp, string Level, string Message)
{
    public int Id { get; init; } = Id;
    public DateTimeOffset Timestamp { get; init; } = Timestamp;
    public string Level { get; init; } = Level;
    public string Message { get; init; } = Message;
}

public static class InMemoryLogStore
{
    private static readonly Lock Sync = new();
    private static int _nextId;
    private static readonly List<LogEntry> _entries = [];

    public static LogEntry Add(string level, string message)
    {
        using (Sync.EnterScope())
        {
            var id = ++_nextId;
            var entry = new LogEntry(id, DateTimeOffset.UtcNow, level, message);
            _entries.Add(entry);
            return entry;
        }
    }

    public static IReadOnlyList<LogEntry> GetLatest(int count)
    {
        using (Sync.EnterScope())
        {
            var start = Math.Max(0, _entries.Count - count);
            // Collection expression with range.
            return [.. _entries[start..]];
        }
    }

    public static (int Info, int Warning, int Error) Summarize()
    {
        using (Sync.EnterScope())
        {
            var info = 0;
            var warning = 0;
            var error = 0;

            foreach (var entry in _entries)
            {
                switch (entry.Level)
                {
                    case "info":
                        info++;
                        break;
                    case "warning":
                        warning++;
                        break;
                    case "error":
                        error++;
                        break;
                }
            }

            return (info, warning, error);
        }
    }
}

public static class TerminalStyling
{
    // Uses the new \e escape sequence for ANSI-enabled terminals.
    public static string GetAnsiDemoMessage() =>
        "\e[36mWelcome to the .NET 10 logging demo!\e[0m " +
        "\e[33mThis string uses the new \\e escape sequence for ANSI colors.\e[0m";
}

