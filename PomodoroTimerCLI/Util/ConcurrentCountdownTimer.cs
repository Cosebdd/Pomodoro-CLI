using System.Diagnostics;

namespace PomodoroTimerCLI.Util;

internal class ConcurrentCountdownTimer(TimeSpan totalTime)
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

    public bool Toggle()
    {
        lock (_lock)
        {
            if (!_stopwatch.IsRunning)
                _stopwatch.Start();
            else
                _stopwatch.Stop();

            return _stopwatch.IsRunning;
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

    public CountdownTimerStatus Status
    {
        get
        {
            lock (_lock)
            {
                var elapsed = GetElapsedTime();
                var isFinished = elapsed >= totalTime;
                elapsed = isFinished ? totalTime : elapsed;
                return new CountdownTimerStatus(elapsed, totalTime - elapsed, _stopwatch.IsRunning, isFinished);
            }
        }
    }

    private TimeSpan GetElapsedTime()
    {
        return
#if DEBUG
    _stopwatch.Elapsed * Program.AppOptions.ElapsedMultiplier;
#else
    _stopwatch.Elapsed;
#endif
    }
}