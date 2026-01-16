using System.Threading.Channels;
using CommandLine;
using CommandLine.Text;
using PomodoroTimerCLI.History;
using PomodoroTimerCLI.Model;
using PomodoroTimerCLI.Options;
using PomodoroTimerCLI.Reporting;
using PomodoroTimerCLI.TimeInterval;
using PomodoroTimerCLI.Util;
using PomodoroTimerCLI.Util.Keyboard;
using PomodoroTimerCLI.Util.Validation;
using Spectre.Console;

namespace PomodoroTimerCLI;

internal static class Program
{
    private static readonly TimeSpan RefreshRate = TimeSpan.FromMilliseconds(50);
    public static Options.Options AppOptions { get; private set; } = null!;

    public static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var parserResult = Parser.Default.ParseArguments<Options.Options, ListOptions>(args);
        parserResult.WithNotParsed(_ => DisplayHelp(parserResult));
        await parserResult.WithParsedAsync<ListOptions>(List);
        await parserResult.WithParsedAsync<Options.Options>(Run);
    }

    private static async Task Run(Options.Options options)
    {
        try
        {
            AppOptions = options;
            var updateChannel = Channel.CreateUnbounded<RunnerStatus>();

            var session = new Session(Guid.NewGuid(), options.PomodoroName);

            var timeConfig = new TimeIntervalConfig(
                TimeSpan.FromMinutes(options.PomodoroTime),
                TimeSpan.FromMinutes(options.RestTime),
                TimeSpan.FromMinutes(options.LongRestTime));

            await using var eventReporter =
                NdjsonFileEventReporter.Create(options.HistoryDir, session, new DateTimeFilePathGenerator());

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

    private static async Task List(ListOptions options)
    {
        try
        {
            using var cts = new CancellationTokenSource();

            var history = await new HistoryReader(options.HistoryDir).ReadHistory(options.Count, cts.Token);
            HistoryRenderer.Render(history);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    static void DisplayHelp(ParserResult<object> result)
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