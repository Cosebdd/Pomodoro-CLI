namespace PomodoroTimerCLI;

public class TimeIntervalConfig(TimeSpan pomodoroTime, TimeSpan restTime, TimeSpan longRestTime)
{
    public TimeSpan PomodoroTime { get; } = pomodoroTime;
    public TimeSpan RestTime { get; } = restTime;
    public TimeSpan LongRestTime { get; } = longRestTime;
}