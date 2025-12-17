namespace PomodoroTimerCLI;

public class PomodoroConfig
{
    public TimeSpan PomodoroTime = TimeSpan.FromMinutes(25);
    public TimeSpan RestTime = TimeSpan.FromMinutes(5);
    public TimeSpan LongRestTime = TimeSpan.FromMinutes(15);
}