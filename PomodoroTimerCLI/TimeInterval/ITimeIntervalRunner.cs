using PomodoroTimerCLI.Util;

namespace PomodoroTimerCLI;

internal interface ITimeIntervalRunner
{
    Task RunAsync(CancellationToken cancellationToken = default);

    void Reset();
    void Toggle();
    void Pause();
    void Resume();
}