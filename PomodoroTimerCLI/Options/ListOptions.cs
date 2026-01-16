using CommandLine;

namespace PomodoroTimerCLI.Options;

[Verb("list", HelpText = "Lists pomodoros from a specified history directory")]
public class ListOptions
{
    [Value(0, MetaName = "count", HelpText = "Number of pomodoros to list (omit to list all).")]
    public int? Count { get; set; }
    
    [Option('d', "history-dir", HelpText = "Directory where pomodoro history is stored", Default = "./")]
    public string HistoryDir { get; set; } = null!;
}