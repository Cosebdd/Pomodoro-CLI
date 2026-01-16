using System.Threading.Channels;
using PomodoroTimerCLI.Model;
using PomodoroTimerCLI.Reporting;
using PomodoroTimerCLI.Util;

namespace PomodoroTimerCLI.TimeInterval;

internal sealed class TimeIntervalRunner(
    TimeSpan refreshRate,
    IEnumerable<ITimeInterval> timeIntervals,
    ChannelWriter<RunnerStatus> updateChannelWriter,
    IEventReporter eventReporter)
    : ITimeIntervalRunner
{
    private (ConcurrentCountdownTimer timer, ITimeInterval interval) _countdown;

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        foreach (var timeInterval in timeIntervals)
        {
            _countdown = (new ConcurrentCountdownTimer(timeInterval.TotalTime), timeInterval);
            if (Program.AppOptions.Autostart)
                await Start();
            try
            {
                do
                {
                    var status = CreateRunnerStatus(_countdown.timer.Status, timeInterval);
                    await updateChannelWriter.WriteAsync(status, cancellationToken);

                    await Task.Delay(refreshRate, cancellationToken);
                    if (status.IntervalStatus!.IsFinished)
                        break;
                } while (true);
            }
            catch (OperationCanceledException)
            {
                await eventReporter.ReportCancel(timeInterval.Id, timeInterval.TotalTime, timeInterval.Title, timeInterval.Type);
                throw;
            }
            catch
            {
                await eventReporter.ReportCrash(timeInterval.Id, timeInterval.TotalTime, timeInterval.Title, timeInterval.Type);
                throw;
            }
            finally
            {
                _countdown.timer.Stop();
            }

            await eventReporter.ReportFinish(timeInterval.Id, timeInterval.TotalTime, timeInterval.Title, timeInterval.Type);
            
        }

        await updateChannelWriter.WriteAsync(CreateFinishedRunnerStatus(), cancellationToken);
    }

    public async Task Reset()
    {
        if (_countdown == default) return;
        _countdown.timer.Reset();
        await eventReporter.ReportReset(_countdown.interval.Id, _countdown.interval.TotalTime, _countdown.interval.Title, _countdown.interval.Type);

    }

    public async Task<bool> Toggle()
    {
        if (_countdown == default) return false;
        var isRunning = _countdown.timer.Toggle();
        Func<Guid, TimeSpan, string, TimeIntervalType, Task> report = isRunning ? eventReporter.ReportStart : eventReporter.ReportStop;
        await report(_countdown.interval.Id, _countdown.interval.TotalTime, _countdown.interval.Title, _countdown.interval.Type);
        return isRunning;
    }

    public async Task Pause()
    {
        if (_countdown == default) return;
        _countdown.timer.Stop();
        await eventReporter.ReportStop(_countdown.interval.Id, _countdown.interval.TotalTime, _countdown.interval.Title, _countdown.interval.Type);
    }

    public async Task Start()
    {
        if (_countdown == default) return;
        _countdown.timer.Start();
        await eventReporter.ReportStart(_countdown.interval.Id, _countdown.interval.TotalTime, _countdown.interval.Title, _countdown.interval.Type);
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