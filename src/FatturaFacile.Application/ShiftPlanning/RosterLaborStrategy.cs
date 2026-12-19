// <copyright file="RosterLaborStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The labour rules and supplements of one jurisdiction, with the calculations the Swiss and the Italian rules share.</summary>
/// <param name="jurisdiction">The jurisdiction the strategy serves.</param>
public abstract class RosterLaborStrategy(string jurisdiction)
{
    /// <summary>Gets the jurisdiction the strategy serves.</summary>
    public string Jurisdiction { get; } = jurisdiction;

    /// <summary>Gets the local hour the night starts.</summary>
    protected abstract int NightStartHour { get; }

    /// <summary>Gets the local hour the night ends (the next morning).</summary>
    protected abstract int NightEndHour { get; }

    /// <summary>Checks a candidate shift against the other shifts of the employee.</summary>
    /// <param name="candidate">The candidate.</param>
    /// <param name="others">The other shifts around it.</param>
    /// <param name="regularNightWork">Whether the employee works at night regularly.</param>
    /// <returns>The findings.</returns>
    public abstract IReadOnlyList<RosterIssue> Validate(RosterPlannedShift candidate, IReadOnlyList<RosterPlannedShift> others, bool regularNightWork);

    /// <summary>Calculates the supplements of a shift.</summary>
    /// <param name="shift">The shift.</param>
    /// <param name="regularNightWork">Whether the employee works at night regularly.</param>
    /// <returns>The breakdown.</returns>
    public abstract RosterSurcharges CalculateSurcharges(RosterPlannedShift shift, bool regularNightWork);

    /// <summary>Gets the rest before the candidate and after it, in minutes, to the closest other shift.</summary>
    /// <param name="candidate">The candidate.</param>
    /// <param name="others">The other shifts.</param>
    /// <returns>The rest on each side; null when no shift lies on that side.</returns>
    protected static IReadOnlyList<(string Side, int? Minutes)> AdjacentRest(RosterPlannedShift candidate, IReadOnlyList<RosterPlannedShift> others)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        ArgumentNullException.ThrowIfNull(others);
        int? before = null;
        int? after = null;
        foreach (var other in others)
        {
            if (other.EndAt <= candidate.StartAt)
            {
                var rest = Minutes(candidate.StartAt - other.EndAt);
                before = before is null ? rest : Math.Min(before.Value, rest);
            }
            else if (other.StartAt >= candidate.EndAt)
            {
                var rest = Minutes(other.StartAt - candidate.EndAt);
                after = after is null ? rest : Math.Min(after.Value, rest);
            }
        }

        return [("before", before), ("after", after)];
    }

    /// <summary>Lists the rests between the shifts, in time order.</summary>
    /// <param name="shifts">The shifts.</param>
    /// <returns>The gaps with their start, end and length in minutes.</returns>
    protected static IReadOnlyList<(DateTime Start, DateTime End, int Minutes)> Gaps(IEnumerable<RosterPlannedShift> shifts)
    {
        ArgumentNullException.ThrowIfNull(shifts);
        var gaps = new List<(DateTime Start, DateTime End, int Minutes)>();
        DateTime? coveredUntil = null;
        foreach (var shift in shifts.OrderBy(s => s.StartAt))
        {
            if (coveredUntil is { } until && shift.StartAt > until)
            {
                gaps.Add((until, shift.StartAt, Minutes(shift.StartAt - until)));
            }

            coveredUntil = coveredUntil is null || shift.EndAt > coveredUntil ? shift.EndAt : coveredUntil;
        }

        return gaps;
    }

    /// <summary>Converts a span to whole minutes.</summary>
    /// <param name="span">The span.</param>
    /// <returns>The minutes, truncated.</returns>
    protected static int Minutes(TimeSpan span) => (int)((long)span.TotalSeconds / 60);

    /// <summary>Splits the worked time of a shift into night, Sunday and holiday minutes.</summary>
    /// <param name="shift">The shift.</param>
    /// <returns>The minutes.</returns>
    protected (int Night, int Sunday, int Holiday) SurchargeMinutes(RosterPlannedShift shift)
    {
        ArgumentNullException.ThrowIfNull(shift);
        var segments = WorkSegments(shift);
        if (segments.Count == 0)
        {
            return (0, 0, 0);
        }

        long night = 0;
        long sunday = 0;
        long holiday = 0;
        var last = RosterZones.LocalDay(Jurisdiction, shift.EndAt);
        for (var day = RosterZones.LocalDay(Jurisdiction, shift.StartAt).AddDays(-1); day <= last; day = day.AddDays(1))
        {
            var next = day.AddDays(1);
            var from = RosterZones.Seconds(RosterZones.StartOfDayUtc(Jurisdiction, day));
            var to = RosterZones.Seconds(RosterZones.StartOfDayUtc(Jurisdiction, next));
            var nightFrom = RosterZones.Seconds(RosterZones.ToUtc(Jurisdiction, day, new TimeOnly(NightStartHour, 0)));
            var nightTo = RosterZones.Seconds(RosterZones.ToUtc(Jurisdiction, next, new TimeOnly(NightEndHour, 0)));
            night += OverlapSeconds(nightFrom, nightTo, segments);
            if (day.DayOfWeek == DayOfWeek.Sunday)
            {
                sunday += OverlapSeconds(from, to, segments);
            }

            if (RosterHolidayCalendar.IsHoliday(Jurisdiction, day))
            {
                holiday += OverlapSeconds(from, to, segments);
            }
        }

        return ((int)(night / 60), (int)(sunday / 60), (int)(holiday / 60));
    }

    /// <summary>Lists the local days the shifts start on.</summary>
    /// <param name="shifts">The shifts.</param>
    /// <returns>The days.</returns>
    protected IReadOnlySet<DateOnly> WorkingDates(IEnumerable<RosterPlannedShift> shifts)
    {
        ArgumentNullException.ThrowIfNull(shifts);
        return new HashSet<DateOnly>(shifts.Select(s => RosterZones.LocalDay(Jurisdiction, s.StartAt)));
    }

    /// <summary>Counts the working days in a row around the candidate, the candidate included.</summary>
    /// <param name="candidate">The candidate.</param>
    /// <param name="others">The other shifts.</param>
    /// <returns>The length of the run.</returns>
    protected int ConsecutiveWorkingDays(RosterPlannedShift candidate, IReadOnlyList<RosterPlannedShift> others)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        ArgumentNullException.ThrowIfNull(others);
        var dates = WorkingDates([.. others, candidate]);
        var day = RosterZones.LocalDay(Jurisdiction, candidate.StartAt);
        var run = 1;
        for (var before = day.AddDays(-1); dates.Contains(before); before = before.AddDays(-1))
        {
            run++;
        }

        for (var after = day.AddDays(1); dates.Contains(after); after = after.AddDays(1))
        {
            run++;
        }

        return run;
    }

    private static long OverlapSeconds(long from, long to, IReadOnlyList<(long Start, long End)> segments) =>
        segments.Sum(s => Math.Max(0L, Math.Min(to, s.End) - Math.Max(from, s.Start)));

    private static List<(long Start, long End)> WorkSegments(RosterPlannedShift shift)
    {
        var start = RosterZones.Seconds(shift.StartAt);
        var end = RosterZones.Seconds(shift.EndAt);
        var pause = shift.BreakMinutes * 60L;
        if (pause <= 0)
        {
            return [(start, end)];
        }

        if (pause >= end - start)
        {
            return [];
        }

        var breakStart = (start + end - pause) / 2;
        return [(start, breakStart), (breakStart + pause, end)];
    }
}
