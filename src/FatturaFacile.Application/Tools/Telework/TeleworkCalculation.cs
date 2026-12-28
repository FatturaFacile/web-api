// <copyright file="TeleworkCalculation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PayrollManagement;

namespace FatturaFacile.Application.Tools.Telework;

/// <summary>
/// The telework share of a calendar year. Every working day has the same hours, so the share is counted in whole half days
/// and a share exactly on a limit is exact. Days without an entry, past or future, count as work at the workplace.
/// </summary>
public static class TeleworkCalculation
{
    /// <summary>The weekly hours used when none are given.</summary>
    public const decimal DefaultWeeklyHours = 40m;

    private const decimal Hundred = 100m;

    private static readonly int[] DefaultWorkdays = [1, 2, 3, 4, 5];

    /// <summary>Calculates a validated input.</summary>
    /// <param name="input">The input.</param>
    /// <param name="rules">The rules of the year.</param>
    /// <returns>The result.</returns>
    public static TeleworkDto Calculate(TeleworkInput input, FrontierRules rules)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(rules);
        var year = input.Year.GetValueOrDefault();
        var workdays = input.Workdays is { Count: > 0 } chosen ? chosen : DefaultWorkdays;
        var weekly = input.WeeklyHours ?? DefaultWeeklyHours;
        var calendar = Calendar(input, year, workdays);
        var hours = (Weekly: weekly, Days: workdays.Count);

        var totals = Totals(month: null, calendar, hours, rules);
        var homeHalves = (2 * totals.HomeDays) + totals.HalfDays;
        var allowedHalves = (int)Math.Floor(rules.BreachPercent * 2 * totals.WorkDays / Hundred);
        var hoursLeft = ((rules.BreachPercent * totals.WorkDays / Hundred) - (homeHalves / 2m)) * weekly / workdays.Count;

        return new TeleworkDto(
            year,
            new TeleworkRulesDto(rules.TeleworkValidFrom, rules.BreachPercent, rules.SocialSecurityThresholdPercent, rules.MaximumNightsAway),
            totals,
            (allowedHalves - homeHalves) / 2m,
            ToolAmounts.Round(hoursLeft),
            totals.TripDays > rules.MaximumNightsAway,
            [.. Enumerable.Range(1, 12).Select(month => Totals(month, calendar.Where(d => d.Date.Month == month), hours, rules))],
            calendar);
    }

    private static List<TeleworkCalendarDayDto> Calendar(TeleworkInput input, int year, IReadOnlyList<int> workdays)
    {
        var holidays = ToolCalendar.Holidays(input.Canton, year, year);
        var entries = (input.Days ?? [])
            .Where(d => d.Date is { } date && date.Year == year)
            .ToDictionary(d => d.Date!.Value, d => d.Kind!);

        List<TeleworkCalendarDayDto> calendar = [];
        for (var date = new DateOnly(year, 1, 1); date.Year == year; date = date.AddDays(1))
        {
            var holiday = holidays.Contains(date);
            var isoDay = (((int)date.DayOfWeek + 6) % 7) + 1;
            var fallback = !workdays.Contains(isoDay) || (holiday && input.ExcludeHolidays)
                ? TeleworkDayKinds.None
                : TeleworkDayKinds.Office;
            calendar.Add(new TeleworkCalendarDayDto(date, entries.GetValueOrDefault(date) ?? fallback, fallback, holiday));
        }

        return calendar;
    }

    private static TeleworkTotalsDto Totals(int? month, IEnumerable<TeleworkCalendarDayDto> days, (decimal Weekly, int Days) hours, FrontierRules rules)
    {
        var counts = days.CountBy(d => d.Kind, StringComparer.Ordinal).ToDictionary(StringComparer.Ordinal);
        var office = counts.GetValueOrDefault(TeleworkDayKinds.Office);
        var home = counts.GetValueOrDefault(TeleworkDayKinds.Home);
        var half = counts.GetValueOrDefault(TeleworkDayKinds.Half);
        var trip = counts.GetValueOrDefault(TeleworkDayKinds.Trip);
        var work = office + home + half + trip;
        var homeHalves = (2 * home) + half;
        var workHalves = 2 * work;

        return new TeleworkTotalsDto(
            month,
            work,
            office,
            home,
            half,
            trip,
            counts.GetValueOrDefault(TeleworkDayKinds.Off),
            ToolAmounts.Round(work * hours.Weekly / hours.Days),
            ToolAmounts.Round(homeHalves * hours.Weekly / hours.Days / 2m),
            work == 0 ? null : Math.Ceiling(homeHalves * Hundred * Hundred / workHalves) / Hundred,
            Level(homeHalves, workHalves, rules));
    }

    private static string Level(int homeHalves, int workHalves, FrontierRules rules)
    {
        var scaled = homeHalves * Hundred;
        return scaled switch
        {
            _ when scaled <= rules.BreachPercent * workHalves => TeleworkLevels.Ok,
            _ when scaled < rules.SocialSecurityThresholdPercent * workHalves => TeleworkLevels.Tax,
            _ => TeleworkLevels.Social,
        };
    }
}
