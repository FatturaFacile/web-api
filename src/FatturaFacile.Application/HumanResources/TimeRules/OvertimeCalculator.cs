// <copyright file="OvertimeCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.TimeReports;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>
/// Works out the overtime of an employee from the recorded working time and the overtime rules of the company. Rules of the same
/// basis form tiers by threshold: the minutes between a threshold and the next one belong to the rule of the lower threshold.
/// Weekly rules count the minutes of an ISO week that the daily rules did not count already.
/// </summary>
/// <param name="rules">The overtime rules.</param>
/// <param name="calculator">The working time calculator.</param>
public sealed class OvertimeCalculator(IRepository<OvertimeRule> rules, TimeReportCalculator calculator)
{
    private const string DayFormat = "yyyy-MM-dd";

    /// <summary>Calculates the overtime of a user in a period.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The overtime.</returns>
    public async Task<OvertimeDto> CalculateAsync(Guid userId, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var report = await calculator.EvaluateAsync(userId, from, to, cancellationToken).ConfigureAwait(false);
        var active = await rules.ListAsync(x => x.IsActive, cancellationToken).ConfigureAwait(false);
        var totals = new Dictionary<string, Band>(StringComparer.Ordinal);
        var weeks = new Dictionary<string, WeekTotals>(StringComparer.Ordinal);
        var days = new List<OvertimeDayDto>();
        foreach (var day in report.Days)
        {
            var date = DateOnly.FromDateTime(day.Date);
            var effective = active.Where(x => x.IsEffectiveOn(date)).ToList();
            var bands = Bands(effective.Where(x => string.Equals(x.Basis, OvertimeBases.Daily, StringComparison.Ordinal)), day.WorkedMinutes, 0);
            var week = WeekKey(date);
            if (!weeks.TryGetValue(week, out var current))
            {
                current = new WeekTotals([.. effective.Where(x => string.Equals(x.Basis, OvertimeBases.Weekly, StringComparison.Ordinal))]);
                weeks[week] = current;
            }

            current.Worked += day.WorkedMinutes;
            current.DailyOvertime += bands.Sum(x => x.Minutes);
            Accumulate(totals, bands);
            days.Add(new OvertimeDayDto(date.ToString(DayFormat, CultureInfo.InvariantCulture), day.WorkedMinutes, [.. bands.Select(Present)]));
        }

        var weekly = new List<OvertimeWeekDto>();
        foreach (var (week, values) in weeks)
        {
            var bands = Bands(values.Rules, values.Worked, values.DailyOvertime);
            Accumulate(totals, bands);
            weekly.Add(new OvertimeWeekDto(week, values.Worked, values.DailyOvertime, [.. bands.Select(Present)]));
        }

        return new OvertimeDto
        {
            EmployeeId = userId,
            From = from.ToString(DayFormat, CultureInfo.InvariantCulture),
            To = to.ToString(DayFormat, CultureInfo.InvariantCulture),
            Days = days,
            Weeks = weekly,
            Totals = [.. totals.Values.Select(Present)],
        };
    }

    private static string WeekKey(DateOnly date) =>
        string.Create(CultureInfo.InvariantCulture, $"{ISOWeek.GetYear(date.ToDateTime(TimeOnly.MinValue)):0000}-W{ISOWeek.GetWeekOfYear(date.ToDateTime(TimeOnly.MinValue)):00}");

    private static List<Band> Bands(IEnumerable<OvertimeRule> source, int workedMinutes, int alreadyCounted)
    {
        var sorted = source.OrderBy(x => x.ThresholdMinutes).ThenBy(x => x.Priority).ThenBy(x => x.Code, StringComparer.Ordinal).ToList();
        var bands = new List<Band>();
        var remainingCredit = alreadyCounted;
        for (var index = 0; index < sorted.Count; index++)
        {
            var rule = sorted[index];
            var ceiling = index + 1 == sorted.Count ? workedMinutes : Math.Min(workedMinutes, sorted[index + 1].ThresholdMinutes);
            var minutes = Math.Max(0, ceiling - rule.ThresholdMinutes);
            var credited = Math.Min(minutes, remainingCredit);
            remainingCredit -= credited;
            minutes -= credited;
            if (minutes > 0)
            {
                bands.Add(new Band(rule, minutes));
            }
        }

        return bands;
    }

    private static void Accumulate(Dictionary<string, Band> totals, List<Band> bands)
    {
        foreach (var band in bands)
        {
            totals[band.Rule.Code] = totals.TryGetValue(band.Rule.Code, out var known) ? known with { Minutes = known.Minutes + band.Minutes } : band;
        }
    }

    private static OvertimeBandDto Present(Band band) => new(
        band.Rule.Code,
        band.Rule.Basis,
        band.Minutes,
        decimal.Round(band.Minutes / 60m, 2, MidpointRounding.AwayFromZero),
        band.Rule.PremiumPercent,
        band.Rule.WageTypeCode);

    private sealed record Band(OvertimeRule Rule, int Minutes);

    private sealed class WeekTotals(IReadOnlyList<OvertimeRule> rules)
    {
        public IReadOnlyList<OvertimeRule> Rules { get; } = rules;

        public int Worked { get; set; }

        public int DailyOvertime { get; set; }
    }
}
