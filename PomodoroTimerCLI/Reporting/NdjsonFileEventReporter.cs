using System.Text.Json;
using System.Text.Json.Serialization;
using PomodoroTimerCLI.Model;
using PomodoroTimerCLI.Util;
using PomodoroTimerCLI.Util.Validation;

namespace PomodoroTimerCLI.Reporting;

internal class NdjsonFileEventReporter : EventReporterBase, IAsyncDisposable
{
    private readonly StreamWriter _writer;
    private readonly Session _session;
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = false, Converters = { new JsonStringEnumConverter() }};

    private NdjsonFileEventReporter(StreamWriter streamWriter, Session session)
    {
        _writer = streamWriter;
        _session = session;
    }

    public static NdjsonFileEventReporter Create(string historyFilePath, Session session, IFilePathGenerator filePathGenerator)
    {
        Verifier.VerifyThat(Directory.Exists(historyFilePath), $"History file directory {historyFilePath} does not exist");

        var path = Path.Combine(historyFilePath, filePathGenerator.GenerateEventFilePath());
        var fs = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Read, bufferSize: 64 * 1024, useAsync: true);
        var writer = new StreamWriter(fs) { AutoFlush = true };
        return new NdjsonFileEventReporter(writer, session);
    }

    protected override async Task Write(Guid intervalId, EventType type, TimeSpan duration, string title, TimeIntervalType timeIntervalType)
    {
        var @event = new Event(Guid.NewGuid(), intervalId, _session.Id, _session.Name, type, DateTime.UtcNow,  duration, title, timeIntervalType);
        var json = JsonSerializer.Serialize(@event, JsonOptions);

        await _semaphore.WaitAsync(CancellationToken.None);
        try
        {
            await _writer.WriteLineAsync(json.AsMemory(), CancellationToken.None);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _writer.DisposeAsync();
        _semaphore.Dispose();
    }
}