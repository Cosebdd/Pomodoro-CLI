using PomodoroTimerCLI.Util;

namespace PomodoroTimerCLI;

internal interface ITimeIntervalRunner
{
    Task RunAsync(CancellationToken cancellationToken = default);

    Task Reset();
    Task<bool> Toggle();
    Task Pause();
    Task Start();
}