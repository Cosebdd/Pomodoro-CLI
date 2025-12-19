using System.Collections.Concurrent;
using System.Threading.Channels;
using PomodoroTimerCLI.Util;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace PomodoroTimerCLI;

internal sealed class StatusRenderer(ChannelReader<RunnerStatus> updateChannelReader)
{
    static StatusRenderer()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
    }

    public Task Render(CancellationToken cancellationToken)
    {
        var iconColumn = new DynamicColumn<string>((s,_) => s);
        var elapsedTimeColumn = new DynamicColumn<TimeSpan>((time, task)  => task.IsFinished ? $"[green]{time:mm\\:ss}[/]" : $"{time:mm\\:ss}");
        var statusColumn = new DynamicColumn<string>((s,_) => s);

        return AnsiConsole
            .Progress()
            .AutoClear(false)
            .HideCompleted(false)
            .Columns(
                new TaskDescriptionColumn(),
                new ProgressBarColumn(),
                iconColumn,
                statusColumn,
                elapsedTimeColumn)
            .StartAsync(async ctx =>
            {
                RunnerStatus? status;
                do
                {
                    status = await updateChannelReader.ReadAsync(cancellationToken);
                    if (status?.IntervalStatus == null)
                        continue;

                    var task = ctx.AddTask(status.IntervalStatus.Interval.Title, maxValue: 1);
                    iconColumn.UpdateValue(task.Id, status.IntervalStatus.Interval.Postfix);

                    await RenderCurrentInterval(task, elapsedTimeColumn, statusColumn, cancellationToken);
                } while (status is { IsCompleted: false });
            });
    }

    private async Task RenderCurrentInterval(ProgressTask task, DynamicColumn<TimeSpan> elapsedTimeColumn, DynamicColumn<string> statusColumn, CancellationToken cancellationToken)
    {
        RunnerStatus? status;
        do
        {
            status = await updateChannelReader.ReadAsync(cancellationToken);
            if (status?.IntervalStatus == null)
                continue;

            elapsedTimeColumn.UpdateValue(task.Id, status.IntervalStatus.IsFinished ? status.IntervalStatus.Elapsed : status.IntervalStatus.Remaining);
            statusColumn.UpdateValue(task.Id, status.IntervalStatus.IsFinished ? ":check_mark_button:" : status.IntervalStatus.IsRunning ? ":right_arrow: " : ":pause_button:");

            var intervalStatus = status.IntervalStatus;
            task.Value = intervalStatus.Percentage;
            task.IsIndeterminate = intervalStatus is { IsRunning: false, IsFinished: false } ;
        } while (status is { IntervalStatus.IsFinished: false });

        task.Description = $"[green]{task.Description}[/]";
        Console.Write("\a");
        Blink(3);
    }

    private void Blink(int times)
    {
        for (int i = 0; i < times; i++)
        {
            Thread.Sleep(300);
            Console.Write("\u001b[?5h");
            Thread.Sleep(300);
            Console.Write("\u001b[?5l");
        }
    }
    
    private class DynamicColumn<T>(Func<T, ProgressTask, string> formatFunction) : ProgressColumn where T : notnull
    {
        private readonly ConcurrentDictionary<int, T> _values = new ();

        public override IRenderable Render(RenderOptions options, ProgressTask task, TimeSpan deltaTime) 
            => _values.TryGetValue(task.Id, out var value) 
                ? new Markup(formatFunction(value, task)) 
                : new Markup(string.Empty);

        public void UpdateValue(int id, T value)
        {
            _values[id] = value;
        }
    }
}