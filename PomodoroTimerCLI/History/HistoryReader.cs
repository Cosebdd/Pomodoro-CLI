using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;
using PomodoroTimerCLI.Model;

namespace PomodoroTimerCLI.History;

internal class HistoryReader(string historyFolder)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = false, Converters = { new JsonStringEnumConverter() }};

    public async Task<IEnumerable<SessionHistory>> ReadHistory(int? count, CancellationToken cancellationToken)
    {
        var eventFiles = Directory
            .EnumerateFiles(historyFolder, "*.ndjson", SearchOption.TopDirectoryOnly)
            .OrderBy(f => f);

        var result = new List<SessionHistory>();

        var leftToTake = count;
        foreach (var eventFile in eventFiles)
        {
            var lines = await File.ReadAllLinesAsync(eventFile, cancellationToken);

            if (leftToTake == null)
                result.AddRange(ReadSession(lines));
            else
            {
                var sessions = ReadSession(lines).Take(leftToTake.Value).ToArray();
                result.AddRange(sessions);
                leftToTake -= sessions.Length;

                if (leftToTake <= 0)
                    break;
            }
        }

        return result;
    }

    private IEnumerable<SessionHistory> ReadSession(string[] content)
    {
        var eventBySession = content.Select(l => JsonSerializer.Deserialize<Event>(l, JsonOptions))
            .OfType<Event>()
            .GroupBy(e => e.SessionId);

        foreach (var session in eventBySession)
        {
            yield return new SessionHistory(
                session.Key,
                session.First().SessionName,
                session.MinBy(s => s.Timestamp)!.Timestamp,
                session.GroupBy(s => s.TimeIntervalId).Select(interval
                        => new TimeIntervalHistory(
                            interval.Key,
                            interval.First().Title,
                            interval.MinBy(e => e.Timestamp)!.Timestamp,
                            interval.MaxBy(e => e.Timestamp)!.Timestamp,
                            interval.First().TimeIntervalType,
                            interval.ToImmutableSortedSet(new EventTimestampComparer())))
                    .ToImmutableSortedSet(new IntervalTimestampComparer()));
        }
    }

    private class IntervalTimestampComparer : IComparer<TimeIntervalHistory>
    {
        public int Compare(TimeIntervalHistory? x, TimeIntervalHistory? y)
        {
            if (ReferenceEquals(x, y)) return 0;
            if (y is null) return 1;
            if (x is null) return -1;
            return x.StartTime.CompareTo(y.StartTime);
        }
    }

    private class EventTimestampComparer : IComparer<Event>
    {
        public int Compare(Event? x, Event? y)
        {
            if (ReferenceEquals(x, y)) return 0;
            if (y is null) return 1;
            if (x is null) return -1;
            return x.Timestamp.CompareTo(y.Timestamp);
        }
    }
}