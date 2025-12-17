namespace PomodoroTimerCLI;

public interface ITimeInterval
{
    TimeSpan TotalTime { get; }
    string Title { get; }
    string Postfix { get; }
};