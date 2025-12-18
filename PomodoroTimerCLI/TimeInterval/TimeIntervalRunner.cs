using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading.Channels;
using PomodoroTimerCLI.Util;
using PomodoroTimerCLI.Util.Extension;

namespace PomodoroTimerCLI;

internal sealed class TimeIntervalRunner(TimeSpan refreshRate, ChannelWriter<RunnerStatus> updateChannelWriter)
    : ITimeIntervalRunner
{
    private readonly ConcurrentQueue<ITimeInterval> _queue = new();

    private ConcurrentCountdownTimer? _countdown;

    public void Enqueue(IEnumerable<ITimeInterval> timeInterval)
    {
        timeInterval.ForEach(_queue.Enqueue);
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        while (_queue.TryDequeue(out var timeInterval))
        {
            _countdown = new ConcurrentCountdownTimer(timeInterval.TotalTime);
            _countdown.Start();
            Debug.Print($"Started countdown");
            try
            {
                do
                {
                    var status = CreateRunnerStatus(_countdown.Status, timeInterval);
                    await updateChannelWriter.WriteAsync(status, cancellationToken);
                    Debug.Print($"Sent status:  {status.IntervalStatus!.Elapsed} {status.IntervalStatus.IsFinished}");
                    
                    await Task.Delay(refreshRate, cancellationToken);
                    if (status.IntervalStatus!.IsFinished)
                        break;
                } while (true);
            }
            finally
            {
                Debug.Print($"Stopped countdown");
                _countdown.Stop();
            }
        }

        await updateChannelWriter.WriteAsync(CreateFinishedRunnerStatus(), cancellationToken);
    }

    public void Reset()
    {
        _countdown?.Reset();
    }

    public void Toggle()
    {
        _countdown?.Toggle();
    }

    public void Pause()
    {
        _countdown?.Stop();
    }

    public void Resume()
    {
        _countdown?.Start();
    }

    private RunnerStatus CreateRunnerStatus(CountdownTimerStatus countdownStatus, ITimeInterval timeInterval)
    {
        var percentage = timeInterval.TotalTime == TimeSpan.Zero ? 0 : countdownStatus.Elapsed / timeInterval.TotalTime;
        return new RunnerStatus(
            new CurrentIntervalStatus(timeInterval, countdownStatus.Elapsed, countdownStatus.Remaining,
                countdownStatus.IsRunning, percentage, countdownStatus.IsFinished),
            false);
    }
    
    private RunnerStatus CreateFinishedRunnerStatus()
    {
        return new RunnerStatus(null, true);
    }
}