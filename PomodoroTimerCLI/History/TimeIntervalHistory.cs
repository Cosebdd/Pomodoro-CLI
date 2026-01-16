using System.Collections.Immutable;

namespace PomodoroTimerCLI.History;

internal record TimeIntervalHistory(Guid Id, string Title, DateTime StartTime, DateTime? EndTime, TimeIntervalType IntervalType, ImmutableSortedSet<Event> Events);