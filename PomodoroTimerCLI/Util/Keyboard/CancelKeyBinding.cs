namespace PomodoroTimerCLI.Util.Keyboard;

internal sealed class CancelKeyBinding : IDisposable
{
    private readonly Action _action;

    public CancelKeyBinding(Action action)
    {
        _action = action;
        Console.CancelKeyPress += OnConsoleOnCancelKeyPress;
    }

    private void OnConsoleOnCancelKeyPress(object? _, ConsoleCancelEventArgs e)
    {
        e.Cancel = true;
        _action();
    }

    public void Dispose()
    {
        Console.CancelKeyPress -= OnConsoleOnCancelKeyPress;
    }
}