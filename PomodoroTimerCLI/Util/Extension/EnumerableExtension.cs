using PomodoroTimerCLI.Model;

namespace PomodoroTimerCLI.Util.Extension;

internal static class EnumerableExtension
{
    public static void ForEach(this IEnumerable<ITimeInterval> items, Action<ITimeInterval> action)
    {
        foreach (var item in items)
        {
            action(item);
        }
    }
}