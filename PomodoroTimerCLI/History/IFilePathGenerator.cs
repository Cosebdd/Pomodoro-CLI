using System.Globalization;

namespace PomodoroTimerCLI.History;

internal interface IFilePathGenerator
{
    string GenerateEventFilePath();
}

internal class DateTimeFilePathGenerator : IFilePathGenerator
{
    public string GenerateEventFilePath()
    {
        var timestamp = DateTime.UtcNow.ToString(
            "yyyy_MM_dd_HH_mm_ss",
            CultureInfo.InvariantCulture);

        var guid = Guid.NewGuid().ToString("N"); 

        return $"{timestamp}_{guid}";
    }
}