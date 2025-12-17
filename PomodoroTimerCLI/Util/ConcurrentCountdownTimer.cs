using System.Diagnostics;

namespace PomodoroTimerCLI.Util;

public class ConcurrentCountdownTimer(ITimeInterval timeInterval)
{
    private readonly Lock _lock = new();

    private readonly Stopwatch _stopwatch = new();

    public void Reset()
    {
        lock (_lock)
            _stopwatch.Reset();
    }

    public void Restart()
    {
        lock (_lock)
            _stopwatch.Restart();
    }

    public void Toggle()
    {
        lock (_lock)
        {
            if (!_stopwatch.IsRunning)
                _stopwatch.Start();
            else
                _stopwatch.Stop();
        }
    }

    public void Start()
    {
        lock (_lock)
            _stopwatch.Start();
    }

    public void Stop()
    {
        lock (_lock)
            _stopwatch.Stop();
    }

    public CountdownStatus Status
    {
        get
        {
            lock (_lock)
            {
                var totalTime = timeInterval.TotalTime;
                var elapsed = GetElapsedTime();
                var isFinished = elapsed >= totalTime;
                elapsed = isFinished ? totalTime : elapsed;
                return new CountdownStatus(elapsed, totalTime - elapsed, _stopwatch.IsRunning,
                    totalTime == TimeSpan.Zero ? 0 : elapsed / totalTime, isFinished);
            }
        }
    }

    private TimeSpan GetElapsedTime()
    {
        return
#if DEBUG
    _stopwatch.Elapsed * 200;
#else
    _stopwatch.Elapsed;
#endif
    }
}