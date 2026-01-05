namespace PomodoroTimerCLI;

internal class TimeIntervalFactory
{
    private readonly TimeIntervalConfig _intervalConfig;

    public TimeIntervalFactory(TimeIntervalConfig intervalConfig)
    {
        _intervalConfig = intervalConfig;
    }

    public ITimeInterval CreatePomodoro(string title)
        => new TimeInterval(_intervalConfig.PomodoroTime, title, ":tomato:", TimeIntervalType.Pomodoro);

    public ITimeInterval CreateLongBreak()
        => new TimeInterval(_intervalConfig.LongRestTime, "Long Break", ":teacup_without_handle:", TimeIntervalType.LongBreak);

    public ITimeInterval CreateShortBreak()
        => new TimeInterval(_intervalConfig.RestTime, "Break", ":person_walking:", TimeIntervalType.ShortBreak);

    private class TimeInterval(TimeSpan totalTime, string title, string postfix, TimeIntervalType type) : ITimeInterval
    {
        public TimeSpan TotalTime { get; } = totalTime;
        public string Title { get; } = title;
        public string Postfix { get; } = postfix;

        public TimeIntervalType Type { get; } = type;
    }
}