namespace PomodoroTimerCLI;

internal class TimeIntervalFactory
{
    private readonly TimeIntervalConfig _intervalConfig;

    public TimeIntervalFactory(TimeIntervalConfig intervalConfig)
    {
        _intervalConfig = intervalConfig;
    }

    public ITimeInterval CreatePomodoro(string title)
        => new TimeInterval(_intervalConfig.PomodoroTime, title, ":tomato:");

    public ITimeInterval CreateLongBreak()
        => new TimeInterval(_intervalConfig.LongRestTime, "Long Break", ":teacup_without_handle:");

    public ITimeInterval CreateShortBreak()
        => new TimeInterval(_intervalConfig.RestTime, "Break", ":person_walking:");

    private class TimeInterval(TimeSpan totalTime, string title, string postfix) : ITimeInterval
    {
        public TimeSpan TotalTime { get; } = totalTime;
        public string Title { get; } = title;
        public string Postfix { get; } = postfix;
    }
}