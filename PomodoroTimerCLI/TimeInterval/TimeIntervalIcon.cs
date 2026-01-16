using PomodoroTimerCLI.Model;

namespace PomodoroTimerCLI.TimeInterval;

internal static class TimeIntervalIcon
{
    private static readonly Dictionary<TimeIntervalType, string> _icons = new Dictionary<TimeIntervalType, string>()
    {
        { TimeIntervalType.LongBreak, ":teacup_without_handle:"},
        { TimeIntervalType.ShortBreak, ":person_walking:"},
        { TimeIntervalType.Pomodoro, ":tomato:"},
    };

    public static string GetIcon(TimeIntervalType type)
    {
        return _icons[type];
    }
}