using System.Diagnostics;

namespace PomodoroTimerCLI.History;

public interface IEventReporter
{
    Task ReportStart(TimeSpan duration, string title, TimeIntervalType timeIntervalType);
    Task ReportFinish(TimeSpan duration, string title, TimeIntervalType timeIntervalType);
    Task ReportCancel(TimeSpan duration, string title, TimeIntervalType timeIntervalType);
    Task ReportStop(TimeSpan duration, string title, TimeIntervalType timeIntervalType);
    Task ReportReset(TimeSpan duration, string title, TimeIntervalType timeIntervalType);
    Task ReportCrash(TimeSpan duration, string title, TimeIntervalType timeIntervalType);
}

internal abstract class EventReporterBase : IEventReporter
{
    public Task ReportStart(TimeSpan duration, string title, TimeIntervalType timeIntervalType)
        => Write(EventType.Start, duration, title, timeIntervalType);

    public Task ReportFinish(TimeSpan duration, string title, TimeIntervalType timeIntervalType)
        => Write(EventType.Finish, duration, title, timeIntervalType);

    public Task ReportCancel(TimeSpan duration, string title, TimeIntervalType timeIntervalType)
        => Write(EventType.Cancel, duration, title, timeIntervalType);

    public Task ReportStop(TimeSpan duration, string title, TimeIntervalType timeIntervalType)
        => Write(EventType.Stop, duration, title, timeIntervalType);

    public Task ReportReset(TimeSpan duration, string title, TimeIntervalType timeIntervalType)
        => Write(EventType.Reset, duration, title, timeIntervalType);

    public Task ReportCrash(TimeSpan duration, string title, TimeIntervalType timeIntervalType)
        => Write(EventType.Crash, duration, title, timeIntervalType);

    protected abstract Task Write(EventType type, TimeSpan duration, string title, TimeIntervalType timeIntervalType);
}

#if DEBUG
internal class DebugConsoleEventReporter : EventReporterBase
{
    protected override Task Write(EventType type, TimeSpan duration, string title, TimeIntervalType timeIntervalType)
    {
        var @event = new Event(Guid.NewGuid(), type, DateTime.UtcNow,  duration, title, timeIntervalType);
        var json = System.Text.Json.JsonSerializer.Serialize(@event);
        Debug.WriteLine(json);
        return Task.CompletedTask;
    }
}
#endif