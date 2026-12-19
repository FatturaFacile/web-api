// <copyright file="HrAnalyticsCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>The dates and numbers the workforce analytics share.</summary>
public static class HrAnalyticsCalendar
{
    /// <summary>The most periods an analysis holds.</summary>
    public const int MaximumPeriods = 240;

    private const int MonthsInYear = 12;
    private const int MonthsInQuarter = 3;
    private const int DaysInWeek = 7;
    private const int WeekdaysInWeek = 5;
    private const int RangeMonths = 11;

    /// <summary>Gets today.</summary>
    /// <param name="clock">The clock.</param>
    /// <returns>The current day.</returns>
    public static DateOnly Today(TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        return DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
    }

    /// <summary>Resolves the range of an analysis: it ends today and starts eleven months before, unless the query says otherwise.</summary>
    /// <param name="filter">The query string.</param>
    /// <param name="today">Today.</param>
    /// <returns>The first and the last day.</returns>
    public static (DateOnly From, DateOnly To) RangeOf(HrAnalyticsFilter filter, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(filter);
        var to = filter.To ?? today;
        var from = filter.From ?? FirstOfMonth(to.AddMonths(-RangeMonths));
        return (from, to);
    }

    /// <summary>Tells whether an employee was employed on a day: hired on or before it and not terminated before it.</summary>
    /// <param name="employee">The employee.</param>
    /// <param name="day">The day.</param>
    /// <returns><see langword="true"/> when the employee worked for the company that day.</returns>
    public static bool IsEmployedOn(Employee employee, DateOnly day)
    {
        ArgumentNullException.ThrowIfNull(employee);
        return employee.HireDate <= day && (employee.TerminationDate is null || employee.TerminationDate >= day);
    }

    /// <summary>Cuts a range into months, quarters or years.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="granularity">The size of the periods.</param>
    /// <returns>The periods, the first and the last cut to the range.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The range holds more than the most periods.</exception>
    public static IReadOnlyList<HrAnalyticsPeriod> Periods(DateOnly from, DateOnly to, string granularity)
    {
        var periods = new List<HrAnalyticsPeriod>();
        var cursor = StartOf(from, granularity);
        while (cursor <= to)
        {
            var naturalEnd = EndOf(cursor, granularity);
            periods.Add(new HrAnalyticsPeriod(LabelOf(cursor, granularity), cursor < from ? from : cursor, naturalEnd > to ? to : naturalEnd));
            if (periods.Count > MaximumPeriods)
            {
                throw HrAnalyticsErrors.RangeTooLong();
            }

            cursor = naturalEnd.AddDays(1);
        }

        return periods;
    }

    /// <summary>Counts the weekdays of a range, both ends included.</summary>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day.</param>
    /// <returns>The days from Monday to Friday.</returns>
    public static int Weekdays(DateOnly start, DateOnly end)
    {
        var days = end.DayNumber - start.DayNumber + 1;
        var weekdays = days / DaysInWeek * WeekdaysInWeek;
        var cursor = start.AddDays(days / DaysInWeek * DaysInWeek);
        while (cursor <= end)
        {
            if (cursor.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday))
            {
                weekdays++;
            }

            cursor = cursor.AddDays(1);
        }

        return weekdays;
    }

    /// <summary>Rounds to two decimals, halves away from zero.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>Rounds to two decimals, halves away from zero.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(double value) => Round((decimal)value);

    /// <summary>Gives a percentage, or nothing when the base is empty.</summary>
    /// <param name="part">The part.</param>
    /// <param name="whole">The whole.</param>
    /// <returns>The percentage with two decimals, or <see langword="null"/>.</returns>
    public static decimal? Rate(decimal part, decimal whole) => whole > 0m ? Round(part / whole * 100m) : null;

    private static DateOnly FirstOfMonth(DateOnly day) => new(day.Year, day.Month, 1);

    private static DateOnly StartOf(DateOnly day, string granularity) => granularity switch
    {
        HrAnalyticsGranularities.Year => new DateOnly(day.Year, 1, 1),
        HrAnalyticsGranularities.Quarter => new DateOnly(day.Year, ((day.Month - 1) / MonthsInQuarter * MonthsInQuarter) + 1, 1),
        _ => FirstOfMonth(day),
    };

    private static DateOnly EndOf(DateOnly start, string granularity) => granularity switch
    {
        HrAnalyticsGranularities.Year => start.AddMonths(MonthsInYear).AddDays(-1),
        HrAnalyticsGranularities.Quarter => start.AddMonths(MonthsInQuarter).AddDays(-1),
        _ => start.AddMonths(1).AddDays(-1),
    };

    private static string LabelOf(DateOnly start, string granularity) => granularity switch
    {
        HrAnalyticsGranularities.Year => start.ToString("yyyy", System.Globalization.CultureInfo.InvariantCulture),
        HrAnalyticsGranularities.Quarter => string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{start.Year}-Q{((start.Month - 1) / MonthsInQuarter) + 1}"),
        _ => start.ToString("yyyy-MM", System.Globalization.CultureInfo.InvariantCulture),
    };
}
