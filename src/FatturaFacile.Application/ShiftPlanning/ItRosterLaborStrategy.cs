// <copyright file="ItRosterLaborStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ShiftPlanning;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The Italian rules (D.Lgs. 66/2003): 11 hours of daily rest, the weekly rest, a limit on night work; the supplements are the usual collective agreement defaults.</summary>
public sealed class ItRosterLaborStrategy() : RosterLaborStrategy(RosterJurisdictions.Italy)
{
    private const int DailyRestMinutes = 660;
    private const int WeeklyRestMinutes = 2100;
    private const int WeeklyRestWithinWeekMinutes = 1440;
    private const int NightWorkerThresholdMinutes = 180;
    private const int NightWorkMaxMinutes = 480;
    private const int OpenHorizonDays = 30;
    private const decimal NightSurchargePercent = 25m;
    private const decimal SundaySurchargePercent = 30m;
    private const decimal HolidaySurchargePercent = 50m;

    /// <inheritdoc/>
    protected override int NightStartHour => 22;

    /// <inheritdoc/>
    protected override int NightEndHour => 6;

    /// <inheritdoc/>
    public override IReadOnlyList<RosterIssue> Validate(RosterPlannedShift candidate, IReadOnlyList<RosterPlannedShift> others, bool regularNightWork)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        ArgumentNullException.ThrowIfNull(others);
        var issues = new List<RosterIssue>();
        foreach (var (side, minutes) in AdjacentRest(candidate, others))
        {
            if (minutes is { } rest && rest < DailyRestMinutes)
            {
                issues.Add(RosterIssue.Blocking("IT.DAILY_REST_11H", ("rest_minutes", rest), ("required_minutes", DailyRestMinutes), ("side", side)));
            }
        }

        issues.AddRange(WeeklyRestIssues(candidate, others));
        if (SurchargeMinutes(candidate).Night >= NightWorkerThresholdMinutes && candidate.WorkedMinutes > NightWorkMaxMinutes)
        {
            issues.Add(RosterIssue.Warning("IT.NIGHT_WORK_MAX_8H", ("worked_minutes", candidate.WorkedMinutes), ("maximum_minutes", NightWorkMaxMinutes)));
        }

        return issues;
    }

    /// <inheritdoc/>
    public override RosterSurcharges CalculateSurcharges(RosterPlannedShift shift, bool regularNightWork)
    {
        ArgumentNullException.ThrowIfNull(shift);
        var (nightMinutes, sunday, holiday) = SurchargeMinutes(shift);
        var night = shift.NightSurchargeApplicable ? nightMinutes : 0;
        return new RosterSurcharges
        {
            WorkedMinutes = shift.WorkedMinutes,
            NightMinutes = night,
            SundayMinutes = sunday,
            HolidayMinutes = holiday,
            OnCallMinutes = shift.IsOnCall ? shift.WorkedMinutes : 0,
            NightWageSurchargePercent = night > 0 ? NightSurchargePercent : null,
            SundayWageSurchargePercent = sunday > 0 ? SundaySurchargePercent : null,
            HolidayWageSurchargePercent = holiday > 0 ? HolidaySurchargePercent : null,
        };
    }

    private static bool HasWeeklyRest(List<RosterPlannedShift> shifts, DateTime weekStart, DateTime weekEnd)
    {
        shifts.Sort((a, b) => a.StartAt.CompareTo(b.StartAt));
        var gaps = new List<(DateTime Start, DateTime End, int Minutes)>(Gaps(shifts));
        var first = shifts[0];
        var last = shifts.MaxBy(s => s.EndAt)!;

        // Before the first and after the last known shift the employee is free for as long as the plan says nothing.
        gaps.Add((first.StartAt.AddDays(-OpenHorizonDays), first.StartAt, OpenHorizonDays * 1440));
        gaps.Add((last.EndAt, last.EndAt.AddDays(OpenHorizonDays), OpenHorizonDays * 1440));
        return gaps.Exists(gap =>
        {
            var inside = Math.Min(RosterZones.Seconds(gap.End), RosterZones.Seconds(weekEnd)) - Math.Max(RosterZones.Seconds(gap.Start), RosterZones.Seconds(weekStart));
            return gap.Minutes >= WeeklyRestMinutes && inside >= WeeklyRestWithinWeekMinutes * 60L;
        });
    }

    private List<RosterIssue> WeeklyRestIssues(RosterPlannedShift candidate, IReadOnlyList<RosterPlannedShift> others)
    {
        var monday = RosterZones.WeekStart(Jurisdiction, candidate.StartAt);
        var weekStart = RosterZones.StartOfDayUtc(Jurisdiction, monday);
        var weekEnd = RosterZones.StartOfDayUtc(Jurisdiction, monday.AddDays(7));
        var shifts = new List<RosterPlannedShift>([.. others, candidate]);
        if (HasWeeklyRest(shifts, weekStart, weekEnd))
        {
            return [];
        }

        var worked = WorkingDates(shifts);
        var weekText = monday.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var freeDay = Enumerable.Range(0, 7).Any(offset => !worked.Contains(monday.AddDays(offset)));
        return freeDay
            ? [RosterIssue.Warning("IT.WEEKLY_REST_35H", ("week_start", weekText))]
            : [RosterIssue.Blocking("IT.WEEKLY_REST_24H", ("week_start", weekText))];
    }
}
