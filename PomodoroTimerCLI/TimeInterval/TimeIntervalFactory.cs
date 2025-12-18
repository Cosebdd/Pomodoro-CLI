namespace PomodoroTimerCLI;

internal class TimeIntervalFactory
{
    private readonly PomodoroConfig _config;

    public TimeIntervalFactory(PomodoroConfig config)
    {
        _config = config;
    }

    public ITimeInterval CreatePomodoro(string title)
        => new TimeInterval(_config.PomodoroTime, title, ":tomato:");

    public ITimeInterval CreateLongBreak()
        => new TimeInterval(_config.LongRestTime, "Long Break", ":teacup_without_handle:");

    public ITimeInterval CreateShortBreak()
        => new TimeInterval(_config.RestTime, "Break", ":person_walking:");

    private class TimeInterval(TimeSpan totalTime, string title, string postfix) : ITimeInterval
    {
        public TimeSpan TotalTime { get; } = totalTime;
        public string Title { get; } = title;
        public string Postfix { get; } = postfix;
    }
}