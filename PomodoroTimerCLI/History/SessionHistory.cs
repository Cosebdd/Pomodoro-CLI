using System.Collections.Immutable;

namespace PomodoroTimerCLI.History;

internal record SessionHistory(Guid Id, string Name, DateTime StartTime, ImmutableSortedSet<TimeIntervalHistory> TimeIntervals);