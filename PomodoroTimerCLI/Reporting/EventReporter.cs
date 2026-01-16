using System.Diagnostics;
using PomodoroTimerCLI.Model;

namespace PomodoroTimerCLI.Reporting;

public interface IEventReporter
{
    Task ReportStart(Guid intervalId, TimeSpan duration, string title, TimeIntervalType timeIntervalType);
    Task ReportFinish(Guid intervalId, TimeSpan duration, string title, TimeIntervalType timeIntervalType);
    Task ReportCancel(Guid intervalId, TimeSpan duration, string title, TimeIntervalType timeIntervalType);
    Task ReportStop(Guid intervalId, TimeSpan duration, string title, TimeIntervalType timeIntervalType);
    Task ReportReset(Guid intervalId, TimeSpan duration, string title, TimeIntervalType timeIntervalType);
    Task ReportCrash(Guid intervalId, TimeSpan duration, string title, TimeIntervalType timeIntervalType);
}

internal abstract class EventReporterBase : IEventReporter
{
    public Task ReportStart(Guid intervalId, TimeSpan duration, string title, TimeIntervalType timeIntervalType)
        => Write(intervalId, EventType.Start, duration, title, timeIntervalType);

    public Task ReportFinish(Guid intervalId, TimeSpan duration, string title, TimeIntervalType timeIntervalType)
        => Write(intervalId, EventType.Finish, duration, title, timeIntervalType);

    public Task ReportCancel(Guid intervalId, TimeSpan duration, string title, TimeIntervalType timeIntervalType)
        => Write(intervalId, EventType.Cancel, duration, title, timeIntervalType);

    public Task ReportStop(Guid intervalId, TimeSpan duration, string title, TimeIntervalType timeIntervalType)
        => Write(intervalId, EventType.Stop, duration, title, timeIntervalType);

    public Task ReportReset(Guid intervalId, TimeSpan duration, string title, TimeIntervalType timeIntervalType)
        => Write(intervalId, EventType.Reset, duration, title, timeIntervalType);

    public Task ReportCrash(Guid intervalId, TimeSpan duration, string title, TimeIntervalType timeIntervalType)
        => Write(intervalId, EventType.Crash, duration, title, timeIntervalType);

    protected abstract Task Write(Guid intervalId, EventType type, TimeSpan duration, string title, TimeIntervalType timeIntervalType);
}

#if DEBUG
internal class DebugConsoleEventReporter(Session session) : EventReporterBase
{
    protected override Task Write(Guid intervalId, EventType type, TimeSpan duration, string title, TimeIntervalType timeIntervalType)
    {
        var @event = new Event(Guid.NewGuid(), intervalId, session.Id, session.Name, type, DateTime.UtcNow,  duration, title, timeIntervalType);
        var json = System.Text.Json.JsonSerializer.Serialize(@event);
        Debug.WriteLine(json);
        return Task.CompletedTask;
    }
}
#endif