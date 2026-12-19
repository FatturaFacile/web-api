// <copyright file="ChRosterLaborStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ShiftPlanning;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The Swiss Labour Act: 11 hours of daily rest (reducible to 8 once a week), at most six days in a row, Sunday work needs a permit; night work starts at 23:00.</summary>
public sealed class ChRosterLaborStrategy() : RosterLaborStrategy(RosterJurisdictions.Switzerland)
{
    private const int DailyRestMinutes = 660;
    private const int ReducedDailyRestMinutes = 480;
    private const int MaxConsecutiveDays = 6;
    private const decimal TemporaryNightSurchargePercent = 25m;
    private const double RegularNightTimeCompensation = 0.10;
    private const decimal SundaySurchargePercent = 50m;

    /// <inheritdoc/>
    protected override int NightStartHour => 23;

    /// <inheritdoc/>
    protected override int NightEndHour => 6;

    /// <inheritdoc/>
    public override IReadOnlyList<RosterIssue> Validate(RosterPlannedShift candidate, IReadOnlyList<RosterPlannedShift> others, bool regularNightWork)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        ArgumentNullException.ThrowIfNull(others);
        return [.. DailyRestIssues(candidate, others), .. ConsecutiveDayIssues(candidate, others), .. SundayIssues(candidate, others)];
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
            NightWageSurchargePercent = night > 0 && !regularNightWork ? TemporaryNightSurchargePercent : null,
            NightTimeCompensationMinutes = night > 0 && regularNightWork ? (int)Math.Round(night * RegularNightTimeCompensation, MidpointRounding.AwayFromZero) : 0,
            SundayWageSurchargePercent = sunday > 0 ? SundaySurchargePercent : null,
            HolidayWageSurchargePercent = holiday > 0 ? SundaySurchargePercent : null,
        };
    }

    private static List<RosterIssue> DailyRestIssues(RosterPlannedShift candidate, IReadOnlyList<RosterPlannedShift> others)
    {
        var issues = new List<RosterIssue>();
        var reductions = ReducedRestsAround(candidate, others);
        foreach (var (side, minutes) in AdjacentRest(candidate, others))
        {
            if (minutes is not { } rest || rest >= DailyRestMinutes)
            {
                continue;
            }

            (string, object?)[] figures = [("rest_minutes", rest), ("required_minutes", DailyRestMinutes), ("side", side)];
            issues.Add(rest < ReducedDailyRestMinutes || reductions > 1
                ? RosterIssue.Blocking("CH.DAILY_REST_11H", figures)
                : RosterIssue.Warning("CH.DAILY_REST_REDUCED", figures));
        }

        return issues;
    }

    private static int ReducedRestsAround(RosterPlannedShift candidate, IReadOnlyList<RosterPlannedShift> others)
    {
        var from = candidate.StartAt.AddDays(-7);
        var to = candidate.EndAt.AddDays(7);
        return Gaps([.. others, candidate]).Count(g => g.Start >= from && g.Start <= to && g.Minutes >= ReducedDailyRestMinutes && g.Minutes < DailyRestMinutes);
    }

    private List<RosterIssue> ConsecutiveDayIssues(RosterPlannedShift candidate, IReadOnlyList<RosterPlannedShift> others)
    {
        var run = ConsecutiveWorkingDays(candidate, others);
        return run > MaxConsecutiveDays
            ? [RosterIssue.Blocking("CH.MAX_CONSECUTIVE_DAYS", ("consecutive_days", run), ("maximum_days", MaxConsecutiveDays))]
            : [];
    }

    private List<RosterIssue> SundayIssues(RosterPlannedShift candidate, IReadOnlyList<RosterPlannedShift> others)
    {
        if (SurchargeMinutes(candidate).Sunday <= 0)
        {
            return [];
        }

        var issues = new List<RosterIssue> { RosterIssue.Warning("CH.SUNDAY_WORK_PERMIT") };
        var worked = WorkingDates([.. others, candidate]);
        var sunday = RosterZones.LocalDay(Jurisdiction, candidate.StartAt);
        if (sunday.DayOfWeek != DayOfWeek.Sunday)
        {
            sunday = sunday.AddDays(1);
        }

        var freeDayExists = Enumerable.Range(1, 6).Any(offset => !worked.Contains(sunday.AddDays(offset)) || !worked.Contains(sunday.AddDays(-offset)));
        if (!freeDayExists)
        {
            issues.Add(RosterIssue.Warning("CH.SUNDAY_COMPENSATORY_REST", ("sunday", sunday.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture))));
        }

        return issues;
    }
}
