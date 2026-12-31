// <copyright file="FiscalCalendarGenerator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// Computes the years and periods of a fiscal calendar. The regular periods of a year follow each other without gap or overlap, and
/// consecutive years do too.
/// </summary>
public static class FiscalCalendarGenerator
{
    /// <summary>
    /// The first fiscal year number a calendar computes.
    /// </summary>
    public const int MinFiscalYear = 1901;

    /// <summary>
    /// The last fiscal year number a calendar computes.
    /// </summary>
    public const int MaxFiscalYear = 9998;

    private const int DaysPerWeek = 7;

    private const int MonthsPerYear = 12;

    private static readonly int[] FourFourFiveWeeks = [4, 4, 5, 4, 4, 5, 4, 4, 5, 4, 4, 5];

    /// <summary>
    /// Computes one fiscal year of a calendar.
    /// </summary>
    /// <param name="calendar">The calendar.</param>
    /// <param name="fiscalYear">The calendar year in which the fiscal year ends.</param>
    /// <returns>The year and its periods.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The year or the start month is out of range.</exception>
    /// <exception cref="ArgumentException">The calendar type is unknown.</exception>
    public static FiscalYearPlan Generate(FiscalCalendar calendar, int fiscalYear)
    {
        ArgumentNullException.ThrowIfNull(calendar);
        ArgumentOutOfRangeException.ThrowIfLessThan(fiscalYear, MinFiscalYear);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(fiscalYear, MaxFiscalYear);
        if (calendar.StartMonth is < 1 or > MonthsPerYear)
        {
            throw new ArgumentOutOfRangeException(nameof(calendar), calendar.StartMonth, "The start month must be between 1 and 12.");
        }

        var regular = calendar.CalendarType switch
        {
            FiscalCalendarTypes.CalendarYear => Monthly(calendar, fiscalYear),
            FiscalCalendarTypes.FourFourFive => FourFourFive(calendar, fiscalYear),
            FiscalCalendarTypes.FiftyTwoFiftyThree => WeekAligned(calendar, fiscalYear),
            _ => throw new ArgumentException("Unknown calendar type.", nameof(calendar)),
        };

        var start = regular[0].StartDate;
        var end = regular[^1].EndDate;
        if (calendar.HasSpecialPeriod)
        {
            var name = string.Create(CultureInfo.InvariantCulture, $"Adjustments {fiscalYear}");
            regular.Add(new CalendarPeriodSpan(FiscalCalendarRules.AdjustmentPeriodNumber, name, end, end));
        }

        return new FiscalYearPlan(fiscalYear, start, end, regular);
    }

    private static DateOnly FirstDayOfMonthOfYear(FiscalCalendar calendar, int fiscalYear, int index)
    {
        var startYear = calendar.StartMonth == 1 ? fiscalYear : fiscalYear - 1;
        return new DateOnly(startYear, calendar.StartMonth, 1).AddMonths(index);
    }

    private static List<CalendarPeriodSpan> Monthly(FiscalCalendar calendar, int fiscalYear)
    {
        var periods = new List<CalendarPeriodSpan>(MonthsPerYear + 1);
        for (var index = 0; index < MonthsPerYear; index++)
        {
            var first = FirstDayOfMonthOfYear(calendar, fiscalYear, index);
            periods.Add(new CalendarPeriodSpan(index + 1, first.ToString("MMMM yyyy", CultureInfo.InvariantCulture), first, first.AddMonths(1).AddDays(-1)));
        }

        return periods;
    }

    private static List<CalendarPeriodSpan> FourFourFive(FiscalCalendar calendar, int fiscalYear)
    {
        var start = YearEnd(calendar, fiscalYear - 1).AddDays(1);
        var end = YearEnd(calendar, fiscalYear);
        var periods = new List<CalendarPeriodSpan>(MonthsPerYear + 1);
        var first = start;
        for (var index = 0; index < MonthsPerYear; index++)
        {
            var last = index == MonthsPerYear - 1 ? end : first.AddDays((FourFourFiveWeeks[index] * DaysPerWeek) - 1);
            periods.Add(new CalendarPeriodSpan(index + 1, WeekPeriodName(index + 1, fiscalYear), first, last));
            first = last.AddDays(1);
        }

        return periods;
    }

    private static List<CalendarPeriodSpan> WeekAligned(FiscalCalendar calendar, int fiscalYear)
    {
        var periods = new List<CalendarPeriodSpan>(MonthsPerYear + 1);
        var first = YearEnd(calendar, fiscalYear - 1).AddDays(1);
        for (var index = 0; index < MonthsPerYear; index++)
        {
            var month = FirstDayOfMonthOfYear(calendar, fiscalYear, index);
            var last = AlignedMonthEnd(calendar, month.Year, month.Month);
            periods.Add(new CalendarPeriodSpan(index + 1, WeekPeriodName(index + 1, fiscalYear), first, last));
            first = last.AddDays(1);
        }

        return periods;
    }

    private static string WeekPeriodName(int number, int fiscalYear) =>
        string.Create(CultureInfo.InvariantCulture, $"P{number:00} {fiscalYear}");

    private static DateOnly YearEnd(FiscalCalendar calendar, int fiscalYear)
    {
        var month = FirstDayOfMonthOfYear(calendar, fiscalYear, MonthsPerYear - 1);
        return AlignedMonthEnd(calendar, month.Year, month.Month);
    }

    private static DateOnly AlignedMonthEnd(FiscalCalendar calendar, int year, int month)
    {
        var monthEnd = new DateOnly(year, month, DateTime.DaysInMonth(year, month));
        var back = ((int)monthEnd.DayOfWeek - (int)calendar.WeekEndDay + DaysPerWeek) % DaysPerWeek;
        return calendar.EndsOnLastWeekdayOfMonth || back <= DaysPerWeek / 2
            ? monthEnd.AddDays(-back)
            : monthEnd.AddDays(DaysPerWeek - back);
    }
}
