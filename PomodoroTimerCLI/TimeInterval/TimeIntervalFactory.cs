namespace PomodoroTimerCLI;

internal class TimeIntervalFactory
{
    private readonly PomodoroConfig _config;

    public TimeIntervalFactory(PomodoroConfig config)
    {
        _config = config;
    }

    public ITimeInterval CreatePomodoro(string title)
        => new TimeInterval(_config.PomodoroTime, title, "🍅");

    public ITimeInterval CreateLongBreak()
        => new TimeInterval(_config.PomodoroTime, "Long Break", "️☕");

    public ITimeInterval CreateShortBreak()
        => new TimeInterval(_config.PomodoroTime, "Break", "🚶🏻‍♂️");

    private class TimeInterval(TimeSpan totalTime, string title, string postfix) : ITimeInterval
    {
        public TimeSpan TotalTime { get; } = totalTime;
        public string Title { get; } = title;
        public string Postfix { get; } = postfix;
    }
}