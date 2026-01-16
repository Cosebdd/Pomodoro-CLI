using CommandLine;
using CommandLine.Text;

namespace PomodoroTimerCLI.Options;

[Verb("run", HelpText = "Run the pomodoro timer")]
public class Options
{
    [Value(0, MetaName = "name", HelpText = "Pomodoro name.", Default = "Pomodoro")]
    public string PomodoroName { get; set; } = null!;

    [Value(1, MetaName = "count", HelpText = "Number of pomodoros (omit to run indefinitely).")]
    public int? NumberOfPomodoros { get; set; }

    [Option('p', "pomodoro", HelpText = "Pomodoro length in minutes.", Default = 25)]
    public int PomodoroTime { get; set; }

    [Option('s', "short-break", HelpText = "Short break length in minutes.", Default = 5)]
    public int RestTime { get; set; }

    [Option('l', "long-break", HelpText = "Long break length in minutes.", Default = 15)]
    public int LongRestTime { get; set; }

    [Option('a', "autostart", HelpText = "Auto-start the next pomodoro/break.", Default = false)]
    public bool Autostart { get; set; }

    [Option('d', "history-dir", HelpText = "Directory where pomodoro history is stored", Default = "./")]
    public string HistoryDir { get; set; } = null!;

#if DEBUG
    [Option('e', "elapsed-multiplier", HelpText = "Time multiplier for testing.", Default = 200)]
    public int ElapsedMultiplier { get; set; }
#endif

    [Usage(ApplicationAlias = "pomodoro")]
    public static IEnumerable<Example> Examples
    {
        get
        {
            yield return new Example(
                "Run indefinitely with defaults",
                new Options());

            yield return new Example(
                "Run 6 pomodoros named Reading",
                new Options { PomodoroName = "Reading", NumberOfPomodoros = 6 });

            yield return new Example(
                "Longer sessions and autostart",
                new Options
                {
                    PomodoroTime = 50,
                    RestTime = 10,
                    LongRestTime = 20,
                    Autostart = true,
                    NumberOfPomodoros = 4
                });
        }
    }
}