// <copyright file="AttendanceWorkdays.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// Turns the punches into minutes. A small state machine walks the punches in time order: a clock in opens work, a break start closes it
/// and opens a break, a break end reopens work, a clock out closes whatever is open. A punch that does not fit the state is ignored, so a
/// duplicated tap never doubles the time. A shift without a clock out adds nothing and is reported open; a shift may cross midnight, the
/// day of the clock in owns it.
/// </summary>
public static class AttendanceWorkdays
{
    private const int NightEndHour = 6;
    private const int SwissNightStartHour = 23;
    private const int ItalianNightStartHour = 22;

    private enum Phase
    {
        Out = 0,
        Work = 1,
        Rest = 2,
    }

    /// <summary>Computes the days of a set of punches.</summary>
    /// <param name="events">The punches that were not voided.</param>
    /// <param name="jurisdiction">The labour regime, which decides the night window.</param>
    /// <param name="isSundayOrHoliday">Tells whether a local day is a Sunday or a public holiday.</param>
    /// <returns>The facts of the days that have a shift, oldest first.</returns>
    public static IReadOnlyList<AttWorkdayFacts> Calculate(IEnumerable<ClockEvent> events, string jurisdiction, Func<DateOnly, bool> isSundayOrHoliday)
    {
        ArgumentNullException.ThrowIfNull(events);
        ArgumentNullException.ThrowIfNull(isSundayOrHoliday);
        var nightStart = string.Equals(jurisdiction, AttJurisdictions.Italy, StringComparison.Ordinal) ? ItalianNightStartHour : SwissNightStartHour;
        var days = new SortedDictionary<DateOnly, Shift>();
        var phase = Phase.Out;
        var since = default(DateTime);
        var current = default(Shift);
        foreach (var item in events.OrderBy(e => e.OccurredAt).ThenBy(e => e.CreatedAt).ThenBy(e => e.Id))
        {
            var at = item.OccurredAt;
            if (Is(item, ClockEventTypes.In) && phase == Phase.Out)
            {
                var day = TimeClock.LocalDay(at);
                if (!days.TryGetValue(day, out current))
                {
                    current = new Shift();
                    days[day] = current;
                }

                phase = Phase.Work;
                since = at;
                current.FirstIn ??= at;
                current.Open = true;
                current.Ids.Add(item.Id);
            }
            else if (current is not null && Is(item, ClockEventTypes.BreakStart) && phase == Phase.Work)
            {
                current.Work.Add((since, at));
                phase = Phase.Rest;
                since = at;
                current.Ids.Add(item.Id);
            }
            else if (current is not null && Is(item, ClockEventTypes.BreakEnd) && phase == Phase.Rest)
            {
                current.Break += AttendanceDays.Minutes(since, at);
                phase = Phase.Work;
                since = at;
                current.Ids.Add(item.Id);
            }
            else if (current is not null && Is(item, ClockEventTypes.Out) && phase != Phase.Out)
            {
                if (phase == Phase.Work)
                {
                    current.Work.Add((since, at));
                }
                else
                {
                    current.Break += AttendanceDays.Minutes(since, at);
                }

                current.LastOut = at;
                current.Open = false;
                current.Ids.Add(item.Id);
                phase = Phase.Out;
            }
        }

        return [.. days.Select(pair => pair.Value.ToFacts(pair.Key, nightStart, isSundayOrHoliday))];
    }

    private static bool Is(ClockEvent item, string eventType) => string.Equals(item.EventType, eventType, StringComparison.Ordinal);

    private sealed class Shift
    {
        public int Break { get; set; }

        public DateTime? FirstIn { get; set; }

        public DateTime? LastOut { get; set; }

        public bool Open { get; set; }

        public List<(DateTime Start, DateTime End)> Work { get; } = [];

        public List<Guid> Ids { get; } = [];

        public AttWorkdayFacts ToFacts(DateOnly day, int nightStart, Func<DateOnly, bool> isSundayOrHoliday)
        {
            var worked = 0;
            var night = 0;
            var holiday = 0;
            foreach (var (start, end) in Work)
            {
                var length = AttendanceDays.Minutes(start, end);
                worked += length;
                for (var offset = 0; offset < length; offset++)
                {
                    var local = TimeClock.ToLocal(start.AddMinutes(offset));
                    if (local.Hour >= nightStart || local.Hour < NightEndHour)
                    {
                        night++;
                    }

                    if (isSundayOrHoliday(DateOnly.FromDateTime(local.DateTime)))
                    {
                        holiday++;
                    }
                }
            }

            return new AttWorkdayFacts(day, worked, Break, FirstIn, LastOut, Open, night, holiday, Ids);
        }
    }
}
