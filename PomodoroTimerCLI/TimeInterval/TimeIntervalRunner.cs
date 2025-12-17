using PomodoroTimerCLI.Util;

namespace PomodoroTimerCLI;

internal sealed class TimeIntervalRunner : ITimeIntervalRunner
{
    private readonly ConcurrentCountdownTimer _countdown;
    private readonly TimeSpan _refreshRate;

    public TimeIntervalRunner(TimeSpan refreshRate, ITimeInterval timeInterval)
    {
        _refreshRate = refreshRate;
        _countdown = new ConcurrentCountdownTimer(timeInterval);
    }

    public async Task RunAsync(Action<CountdownStatus>? callback, CancellationToken cancellationToken)
    {
        _countdown.Start();
        try
        {
            CountdownStatus status;
            do
            {
                status = _countdown.Status;
                callback?.Invoke(status);
                
                if (status.IsFinished)
                    break;
                
                await Task.Delay(_refreshRate, cancellationToken);
            } while (true);
        }
        finally
        {
            _countdown.Stop();
        }
    }

    public void Reset()
    {
        _countdown.Reset();
    }
    
    public void Toggle()
    {
        _countdown.Toggle();
    }
   
    public void Pause()
    {
        _countdown.Stop();
    }

    public void Resume()
    {
        _countdown.Start();
    }
}