namespace PomodoroTimerCLI.Util.Validation;

internal static class Verifier
{
    public static void VerifyThat(bool condition, string errorMessage)
    {
        ArgumentNullException.ThrowIfNull(errorMessage);
        if (!condition)
            throw new ValidationException(errorMessage);
    }
}