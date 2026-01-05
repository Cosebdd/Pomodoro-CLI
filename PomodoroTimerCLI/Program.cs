using System.Threading.Channels;
using CommandLine;
using CommandLine.Text;
using PomodoroTimerCLI.History;
using PomodoroTimerCLI.Util;
using PomodoroTimerCLI.Util.Validation;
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
        try
        {
            AppOptions = options;

            var updateChannel = Channel.CreateUnbounded<RunnerStatus>();

            var timeConfig = new TimeIntervalConfig(
                TimeSpan.FromMinutes(options.PomodoroTime),
                TimeSpan.FromMinutes(options.RestTime),
                TimeSpan.FromMinutes(options.LongRestTime));

            await using var eventReporter =
                NdjsonFileEventReporter.Create(options.HistoryDir, new DateTimeFilePathGenerator());

            var runner = new TimeIntervalRunner(RefreshRate,
                TimeIntervalSequenceFactory.CreateTimeIntervalSequence(timeConfig), updateChannel.Writer,
                eventReporter);
            var keyboardListener = new KeyboardListener(runner);
            var renderer = new StatusRenderer(updateChannel.Reader);

            using var cts = new CancellationTokenSource();

            var renderTask = renderer.Render(cts.Token);
            var intervalTask = runner.RunAsync(cts.Token);

            _ = keyboardListener.StartAsync(cts);


            await Task.WhenAll(renderTask, intervalTask);
        }
        catch (OperationCanceledException)
        {
            AnsiConsole.MarkupLine("[red]Cancelled[/]");
        }
        catch (ValidationException ex)
        {
            AnsiConsole.MarkupLine("[red]The application failed to start due to a validation error:[/]");
            AnsiConsole.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine("[red]The application has encountered an error.[/]");
            AnsiConsole.WriteException(ex);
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