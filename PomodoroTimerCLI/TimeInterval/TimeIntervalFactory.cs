using PomodoroTimerCLI.Model;

namespace PomodoroTimerCLI.TimeInterval;

internal class TimeIntervalFactory
{
    private readonly TimeIntervalConfig _intervalConfig;

    public TimeIntervalFactory(TimeIntervalConfig intervalConfig)
    {
        _intervalConfig = intervalConfig;
    }

    public ITimeInterval CreatePomodoro(string title)
        => new TimeInterval(Guid.NewGuid(), _intervalConfig.PomodoroTime, title, TimeIntervalIcon.GetIcon(TimeIntervalType.Pomodoro), TimeIntervalType.Pomodoro);

    public ITimeInterval CreateLongBreak()
        => new TimeInterval(Guid.NewGuid(), _intervalConfig.LongRestTime, "Long Break", TimeIntervalIcon.GetIcon(TimeIntervalType.LongBreak), TimeIntervalType.LongBreak);

    public ITimeInterval CreateShortBreak()
        => new TimeInterval(Guid.NewGuid(), _intervalConfig.RestTime, "Break", TimeIntervalIcon.GetIcon(TimeIntervalType.ShortBreak), TimeIntervalType.ShortBreak);

    private class TimeInterval(Guid id, TimeSpan totalTime, string title, string postfix, TimeIntervalType type) : ITimeInterval
    {
        public Guid Id { get; } = id;
        public TimeSpan TotalTime { get; } = totalTime;
        public string Title { get; } = title;
        public string Postfix { get; } = postfix;

        public TimeIntervalType Type { get; } = type;
    }
}