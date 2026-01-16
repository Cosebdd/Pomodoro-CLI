using PomodoroTimerCLI.Model;

namespace PomodoroTimerCLI.TimeInterval;

public static class TimeIntervalSequenceFactory
{
    public static IEnumerable<ITimeInterval> CreateTimeIntervalSequence(TimeIntervalConfig timeIntervalConfig)
    {
        var numberOfPomodoros = Program.AppOptions.NumberOfPomodoros;
        return numberOfPomodoros == null
            ? InfiniteSequence(timeIntervalConfig) 
            : InfiniteSequence(timeIntervalConfig).Take(numberOfPomodoros.Value * 2);
    }

    private static IEnumerable<ITimeInterval> InfiniteSequence(TimeIntervalConfig timeIntervalConfig)
    {
        var intervalFactory = new TimeIntervalFactory(timeIntervalConfig);
        var pomodoroName = Program.AppOptions.PomodoroName;

        var i = 1;
        while (true)
        {
            var (pomodoro, breakInterval) = CreatePomodoroBreakPair();
            yield return pomodoro;
            yield return breakInterval;
            i++;
        }

        (ITimeInterval pomodoroInterval, ITimeInterval breakInterval) CreatePomodoroBreakPair()
        {
            return (intervalFactory.CreatePomodoro($"{pomodoroName} {i}"),
            i % 4 == 0 ? intervalFactory.CreateLongBreak() : intervalFactory.CreateShortBreak());
        }
        // ReSharper disable once IteratorNeverReturns
    }
}