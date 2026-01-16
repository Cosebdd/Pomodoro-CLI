namespace PomodoroTimerCLI.History;

internal enum EventType
{
    Start,
    Finish,
    Cancel,
    Stop,
    Reset,
    Crash
}

internal record Event(Guid Id, Guid TimeIntervalId, Guid SessionId, string SessionName, EventType EventType, DateTime Timestamp, TimeSpan Duration, string Title, TimeIntervalType TimeIntervalType);