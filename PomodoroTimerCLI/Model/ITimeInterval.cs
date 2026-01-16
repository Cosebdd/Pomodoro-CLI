namespace PomodoroTimerCLI.Model;

public interface ITimeInterval
{
    Guid Id { get; }
    TimeSpan TotalTime { get; }
    string Title { get; }
    string Postfix { get; }
    TimeIntervalType Type { get; }
};