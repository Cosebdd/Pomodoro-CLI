using System.Threading.Channels;
using CommandLine;
using PomodoroTimerCLI.Util;
using Spectre.Console;

namespace PomodoroTimerCLI;

internal static class Program
{
    private static readonly TimeSpan RefreshRate = TimeSpan.FromMilliseconds(50);

    public class Options
    {
        [Option('s', "start", Required = false, HelpText = "Set output to verbose messages.")]
        public bool Start { get; set; }
    }

    public static async Task Main(string[] args)
    {
        var intervalFactory = new TimeIntervalFactory(new PomodoroConfig());
        ICollection<ITimeInterval> pomodoros = [
            intervalFactory.CreatePomodoro("Test pomodoro 1"),
            intervalFactory.CreateShortBreak(),
            intervalFactory.CreatePomodoro("Test pomodoro 2"),
            intervalFactory.CreateShortBreak(),
            intervalFactory.CreatePomodoro("Test pomodoro 3"),
            intervalFactory.CreateShortBreak(),
            intervalFactory.CreatePomodoro("Test pomodoro 4"),
            intervalFactory.CreateLongBreak(),
        ];

        var updateChannel = Channel.CreateUnbounded<RunnerStatus>();

        var runner = new TimeIntervalRunner(RefreshRate, updateChannel.Writer);
        var keyboardListener = new KeyboardListener(runner);
        var renderer = new StatusRenderer(updateChannel.Reader);

        using var cts = new CancellationTokenSource();

        runner.Enqueue(pomodoros);
        
        var renderTask = renderer.Render(cts.Token);
        var intervalTask = runner.RunAsync(cts.Token);

        _ = keyboardListener.StartAsync(cts);

        try
        {
            await Task.WhenAll(renderTask, intervalTask);
            
            Console.Write("\u001b[?5h");   // enable reverse video (flash)
            Thread.Sleep(1000);
            Console.Write("\u001b[?5l");   // disable
        }
        catch (OperationCanceledException)
        {
            AnsiConsole.MarkupLine("[red]Cancelled[/]");
        }
    }
}