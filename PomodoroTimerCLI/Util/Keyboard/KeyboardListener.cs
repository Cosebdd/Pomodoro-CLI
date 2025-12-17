namespace PomodoroTimerCLI.Util;

internal class KeyboardListener
{
    private readonly TimeIntervalRunner _runner;

    public KeyboardListener(TimeIntervalRunner runner)
    {
        _runner = runner;
    }

    public Task StartAsync(CancellationTokenSource cts)
    {
        return Task.Run(() =>
        {
            using var _ = new CancelKeyBinding(cts.Cancel);
            
            while (!cts.Token.IsCancellationRequested)
            {
                var key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.R && key.Modifiers.HasFlag(ConsoleModifiers.Control))
                {
                    _runner.Reset();
                }
                else if (key.Key == ConsoleKey.Spacebar)
                {
                    _runner.Toggle();
                }
            }
        });
    }
}