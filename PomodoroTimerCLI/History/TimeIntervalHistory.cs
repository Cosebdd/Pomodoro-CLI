using System.Collections.Immutable;
using PomodoroTimerCLI.Model;

namespace PomodoroTimerCLI.History;

internal record TimeIntervalHistory(Guid Id, string Title, DateTime StartTime, DateTime? EndTime, TimeIntervalType IntervalType, ImmutableSortedSet<Event> Events);