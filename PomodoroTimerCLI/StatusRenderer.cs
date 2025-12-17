using PomodoroTimerCLI.Util;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace PomodoroTimerCLI;

internal sealed class StatusRenderer(ITimeInterval timeInterval) : IDisposable
{
    private readonly SemaphoreSlim _statusSignal = new(0, int.MaxValue);

    private CountdownStatus _lastStatus = new ();

    static StatusRenderer()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
    }

    public Task Render(CancellationToken token)
    {
        return AnsiConsole
            .Progress()
            .AutoClear(false)
            .HideCompleted(false)
            .Columns(
                new TaskDescriptionColumn(),
                new PomodoroStateColumn(() => _lastStatus),
                new ProgressBarColumn(),
                new PomodoroTimeLeftColumn(() => _lastStatus, timeInterval.Postfix))
            .StartAsync(async ctx =>
            {
                var task = ctx.AddTask(timeInterval.Title, maxValue: 1);
                _lastStatus = new();
                
                do
                {
                    await _statusSignal.WaitAsync(token);
                    task.Value = _lastStatus.Percentage;
                    task.IsIndeterminate = _lastStatus is { IsRunning: false, IsFinished: false };
                } while (!_lastStatus.IsFinished);

                task.Description = $"[green]{timeInterval.Title}[/]";
            });
    }

    public void OnStatus(CountdownStatus status)
    {
        _lastStatus = status;
        _statusSignal.Release();
    }

    private class PomodoroStateColumn(Func<CountdownStatus> getStatus) : ProgressColumn
    {
        public override IRenderable Render(RenderOptions options, ProgressTask task, TimeSpan deltaTime)
        {
            var status = getStatus();
            var text = status.IsFinished ? "✅ " : status.IsRunning ? "▶️" : "⏸️";
            return new Markup(text);
        }
    }

    private class PomodoroTimeLeftColumn(Func<CountdownStatus> getStatus, string postfix) : ProgressColumn
    {
        public override IRenderable Render(RenderOptions options, ProgressTask task, TimeSpan deltaTime)
        {
            var status = getStatus();
            var text = status.IsFinished ? $"{postfix} [green]{getStatus().Elapsed:mm\\:ss}[/]" : $"{postfix} {getStatus().Remaining:mm\\:ss}";
            return new Markup(text);
        }
    }

    public void Dispose()
    {
        _statusSignal.Dispose();
    }
}