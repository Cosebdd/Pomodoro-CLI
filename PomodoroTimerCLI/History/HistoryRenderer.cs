using PomodoroTimerCLI.TimeInterval;
using Spectre.Console;

namespace PomodoroTimerCLI.History;

internal class HistoryRenderer
{
    public static void Render(IEnumerable<SessionHistory> history)
    {
        foreach (var session in history)
        {
            var intervals = session
                .TimeIntervals
                .Select(i => $"{TimeIntervalIcon.GetIcon(i.IntervalType)} {i.Title} {i.StartTime:t} -> {i.EndTime:t} {i.Events.Last().EventType}");

            var intervalsOutput = new Markup(string.Join('\n', intervals));
            
            var panel = new Panel(intervalsOutput).Header($"{session.Name} {session.StartTime:d}");
            AnsiConsole.Write(panel);
        }
    }
}