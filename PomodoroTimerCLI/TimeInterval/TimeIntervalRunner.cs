using System.Threading.Channels;
using PomodoroTimerCLI.Util;

namespace PomodoroTimerCLI;

internal sealed class TimeIntervalRunner(
    TimeSpan refreshRate,
    IEnumerable<ITimeInterval> timeIntervals,
    ChannelWriter<RunnerStatus> updateChannelWriter)
    : ITimeIntervalRunner
{
    private ConcurrentCountdownTimer? _countdown;

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        foreach (var timeInterval in timeIntervals)
        {
            _countdown = new ConcurrentCountdownTimer(timeInterval.TotalTime);
            if (Program.AppOptions.Autostart)
                _countdown.Start();
            try
            {
                do
                {
                    var status = CreateRunnerStatus(_countdown.Status, timeInterval);
                    await updateChannelWriter.WriteAsync(status, cancellationToken);

                    await Task.Delay(refreshRate, cancellationToken);
                    if (status.IntervalStatus!.IsFinished)
                        break;
                } while (true);
            }
            finally
            {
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