using PomodoroTimerCLI.Util;

namespace PomodoroTimerCLI;

internal interface ITimeIntervalRunner
{
    Task RunAsync(Action<CountdownStatus>? callback = null, CancellationToken cancellationToken = default);

    void Reset();
    void Toggle();
    void Pause();
    void Resume();
}