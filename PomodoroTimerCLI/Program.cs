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
        var pomodoro = intervalFactory.CreatePomodoro("Test pomodoro");

        using var renderer = new StatusRenderer(pomodoro);
        var runner = new TimeIntervalRunner(RefreshRate, pomodoro);
        var keyboardListener = new KeyboardListener(runner);

        using var cts = new CancellationTokenSource();

        var renderTask = renderer.Render(cts.Token);
        var intervalTask = runner.RunAsync(renderer.OnStatus, cts.Token);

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