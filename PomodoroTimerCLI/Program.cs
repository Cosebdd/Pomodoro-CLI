using System.Threading.Channels;
using CommandLine;
using CommandLine.Text;
using PomodoroTimerCLI.Util;
using Spectre.Console;

namespace PomodoroTimerCLI;

internal static class Program
{
    private static readonly TimeSpan RefreshRate = TimeSpan.FromMilliseconds(50);
    public static Options AppOptions { get; private set; } = null!;

    public static async Task Main(string[] args)
    {
        var parserResult = Parser.Default.ParseArguments<Options>(args);
        await parserResult
            .WithNotParsed(_ => DisplayHelp(parserResult))
            .WithParsedAsync(Run);
    }

    private static async Task Run(Options options)
    {
        AppOptions = options;

        var updateChannel = Channel.CreateUnbounded<RunnerStatus>();

        var timeConfig = new TimeIntervalConfig(
            TimeSpan.FromMinutes(options.PomodoroTime),
            TimeSpan.FromMinutes(options.RestTime),
            TimeSpan.FromMinutes(options.LongRestTime));

        var runner = new TimeIntervalRunner(RefreshRate,
            TimeIntervalSequenceFactory.CreateTimeIntervalSequence(timeConfig), updateChannel.Writer);
        var keyboardListener = new KeyboardListener(runner);
        var renderer = new StatusRenderer(updateChannel.Reader);

        using var cts = new CancellationTokenSource();

        var renderTask = renderer.Render(cts.Token);
        var intervalTask = runner.RunAsync(cts.Token);

        _ = keyboardListener.StartAsync(cts);

        try
        {
            await Task.WhenAll(renderTask, intervalTask);
        }
        catch (OperationCanceledException)
        {
            AnsiConsole.MarkupLine("[red]Cancelled[/]");
        }
    }

    static void DisplayHelp(ParserResult<Options> result)
    {
        var helpText = HelpText.AutoBuild(result, h =>
            {
                h.AdditionalNewLineAfterOption = true;
                h.Heading = "PomodoroTimerCLI";
                h.Copyright = "Copyright (C) 2025";
                return h;
            },
            e => e);

        Console.WriteLine(helpText);
    }
}