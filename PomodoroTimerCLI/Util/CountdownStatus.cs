namespace PomodoroTimerCLI.Util;

public record CountdownStatus(TimeSpan Elapsed, TimeSpan Remaining, bool IsRunning, double Percentage, bool IsFinished)
{
    public CountdownStatus() : this(default, default, default, default, default){}
}
