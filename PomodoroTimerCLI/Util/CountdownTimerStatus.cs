namespace PomodoroTimerCLI.Util;

internal record CountdownTimerStatus(TimeSpan Elapsed, TimeSpan Remaining, bool IsRunning, bool IsFinished);