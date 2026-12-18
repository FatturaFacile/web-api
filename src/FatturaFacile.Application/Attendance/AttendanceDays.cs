// <copyright file="AttendanceDays.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// Turns the clock events into minutes. A small state machine walks the events in time order: a clock in opens work, a break start closes
/// it and opens a break, a break end reopens work, a clock out closes whatever is open. An event that does not fit the state is ignored, so
/// a duplicated tap never doubles the time. A shift may cross midnight: the day of its clock in owns it.
/// </summary>
public static class AttendanceDays
{
    /// <summary>The state of a shift at work.</summary>
    public const string Working = "working";

    /// <summary>The state of a shift on a break.</summary>
    public const string OnBreak = "on_break";

    /// <summary>The state without an open shift.</summary>
    public const string ClockedOut = "clocked_out";

    private enum Phase
    {
        Out = 0,
        Work = 1,
        Rest = 2,
    }

    /// <summary>Adds the events up per day.</summary>
    /// <param name="events">The events that were not deleted.</param>
    /// <returns>The figures of the days, oldest first.</returns>
    public static IReadOnlyList<AttDayFigures> Walk(IEnumerable<ClockEvent> events)
    {
        ArgumentNullException.ThrowIfNull(events);
        var ordered = events.OrderBy(e => e.OccurredAt).ThenBy(e => e.CreatedAt).ThenBy(e => e.Id).ToList();
        var days = new SortedDictionary<DateOnly, Accumulator>();
        var phase = Phase.Out;
        DateTime since = default;
        var shiftDay = default(DateOnly);
        foreach (var item in ordered)
        {
            var at = item.OccurredAt;
            if (Is(item, ClockEventTypes.In) && phase == Phase.Out)
            {
                shiftDay = TimeClock.LocalDay(at);
                var opened = Of(days, shiftDay);
                phase = Phase.Work;
                since = at;
                opened.FirstIn ??= at;
                opened.Ids.Add(item.Id);
                opened.Track(phase, since);
            }
            else if (Is(item, ClockEventTypes.BreakStart) && phase == Phase.Work)
            {
                var paused = Of(days, shiftDay);
                paused.Worked += Minutes(since, at);
                phase = Phase.Rest;
                since = at;
                paused.Ids.Add(item.Id);
                paused.Track(phase, since);
            }
            else if (Is(item, ClockEventTypes.BreakEnd) && phase == Phase.Rest)
            {
                var resumed = Of(days, shiftDay);
                resumed.Break += Minutes(since, at);
                phase = Phase.Work;
                since = at;
                resumed.Ids.Add(item.Id);
                resumed.Track(phase, since);
            }
            else if (Is(item, ClockEventTypes.Out) && phase != Phase.Out)
            {
                var closed = Of(days, shiftDay);
                closed.Worked += phase == Phase.Work ? Minutes(since, at) : 0;
                closed.Break += phase == Phase.Rest ? Minutes(since, at) : 0;
                closed.LastOut = at;
                closed.Ids.Add(item.Id);
                closed.Track(Phase.Out, since);
                phase = Phase.Out;
            }
        }

        return [.. days.Select(pair => pair.Value.ToFigures(pair.Key))];
    }

    /// <summary>Counts the whole minutes between two instants.</summary>
    /// <param name="from">The start.</param>
    /// <param name="to">The end.</param>
    /// <returns>The minutes, never negative.</returns>
    public static int Minutes(DateTime from, DateTime to) => Math.Max(0, (int)Math.Floor((to - from).TotalMinutes));

    /// <summary>Gives the minutes of break the labour law requires after the worked minutes.</summary>
    /// <param name="jurisdiction">The labour regime.</param>
    /// <param name="workedMinutes">The worked minutes.</param>
    /// <returns>The required break minutes.</returns>
    public static int RequiredBreakMinutes(string jurisdiction, int workedMinutes) =>
        (string.Equals(jurisdiction, Domain.Attendance.AttJurisdictions.Switzerland, StringComparison.Ordinal), workedMinutes) switch
        {
            (true, > 540) => 60,
            (true, > 420) => 30,
            (true, > 330) => 15,
            (false, > 360) => 10,
            _ => 0,
        };

    private static bool Is(ClockEvent item, string eventType) => string.Equals(item.EventType, eventType, StringComparison.Ordinal);

    private static Accumulator Of(SortedDictionary<DateOnly, Accumulator> days, DateOnly day)
    {
        if (!days.TryGetValue(day, out var found))
        {
            found = new Accumulator();
            days[day] = found;
        }

        return found;
    }

    private sealed class Accumulator
    {
        public int Worked { get; set; }

        public int Break { get; set; }

        public DateTime? FirstIn { get; set; }

        public DateTime? LastOut { get; set; }

        public Phase State { get; private set; }

        public DateTime? IntervalStartedAt { get; private set; }

        public List<Guid> Ids { get; } = [];

        public void Track(Phase phase, DateTime since)
        {
            State = phase;
            IntervalStartedAt = phase == Phase.Out ? null : since;
        }

        public AttDayFigures ToFigures(DateOnly day) => new(
            day,
            Worked,
            Break,
            FirstIn,
            LastOut,
            State switch { Phase.Work => Working, Phase.Rest => OnBreak, Phase.Out => ClockedOut, _ => ClockedOut },
            IntervalStartedAt,
            Ids);
    }
}
