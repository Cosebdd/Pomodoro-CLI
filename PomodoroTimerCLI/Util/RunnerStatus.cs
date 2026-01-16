using PomodoroTimerCLI.Model;

namespace PomodoroTimerCLI.Util;

internal record RunnerStatus(CurrentIntervalStatus? IntervalStatus, bool IsCompleted);

public record CurrentIntervalStatus(ITimeInterval Interval, TimeSpan Elapsed, TimeSpan Remaining, bool IsRunning, double Percentage, bool IsFinished);