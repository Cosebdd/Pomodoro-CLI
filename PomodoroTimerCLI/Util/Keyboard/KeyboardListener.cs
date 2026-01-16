using PomodoroTimerCLI.TimeInterval;
using Spectre.Console;

namespace PomodoroTimerCLI.Util.Keyboard;

internal class KeyboardListener
{
    private readonly TimeIntervalRunner _runner;

    public KeyboardListener(TimeIntervalRunner runner)
    {
        _runner = runner;
    }

    public Task StartAsync(CancellationTokenSource cts)
    {
        return Task.Run( async () =>
        {
            try
            {
                using var _ = new CancelKeyBinding(cts.Cancel);
            
                while (!cts.Token.IsCancellationRequested)
                {
                    if (!Console.KeyAvailable)
                    {
                        await Task.Delay(50, cts.Token);
                        continue;
                    }

                    var key = Console.ReadKey(true);

                    if (key.Key == ConsoleKey.R && key.Modifiers.HasFlag(ConsoleModifiers.Control))
                    {
                        await _runner.Reset();
                    }
                    else if (key.Key == ConsoleKey.Spacebar)
                    {
                        await _runner.Toggle();
                    }
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception e)
            {
                AnsiConsole.WriteException(e);
            }
        });
    }
}