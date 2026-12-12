// <copyright file="F24DeadlineCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Treasury.Scadenzario;

/// <summary>
/// The Italian F24 deadlines of a year (Laravel "F24DeadlineCalendar"): a day on a weekend or a public holiday moves to the next working
/// day.
/// </summary>
public static class F24DeadlineCalendar
{
    private static readonly (int Month, int Day)[] Holidays = [(1, 1), (1, 6), (4, 25), (5, 1), (6, 2), (8, 15), (11, 1), (12, 8), (12, 25), (12, 26)];

    /// <summary>Lists the deadlines of a year, by day and kind.</summary>
    /// <param name="year">The year.</param>
    /// <returns>The deadlines.</returns>
    public static IReadOnlyList<F24Deadline> ForYear(int year)
    {
        var deadlines = new List<F24Deadline>();
        for (var month = 1; month <= 12; month++)
        {
            var period = new DateOnly(year, month, 1).AddMonths(-1).ToString("yyyy-MM", CultureInfo.InvariantCulture);
            deadlines.Add(Make("vat_monthly", period, year, month, 16, "60" + period[5..]));
            deadlines.Add(Make("withholding", period, year, month, 16, "1040"));
            deadlines.Add(Make("social_security", period, year, month, 16));
        }

        var current = year.ToString(CultureInfo.InvariantCulture);
        var previous = (year - 1).ToString(CultureInfo.InvariantCulture);
        deadlines.AddRange(
        [
            Make("vat_annual_balance", previous, year, 3, 16, "6099"),
            Make("vat_quarterly", current + "-Q1", year, 5, 16, "6031"),
            Make("vat_quarterly", current + "-Q2", year, 8, 20, "6032"),
            Make("vat_quarterly", current + "-Q3", year, 11, 16, "6033"),
            Make("vat_advance", current, year, 12, 27, "6013", "6035"),
            Make("income_tax_balance", previous, year, 6, 30, "4001", "2003", "3800"),
            Make("income_tax_first_advance", current, year, 6, 30, "4033", "2001", "3812"),
            Make("income_tax_second_advance", current, year, 11, 30, "4034", "2002", "3812"),
            Make("stamp_duty_einvoice", previous + "-Q4", year, 2, DateTime.DaysInMonth(year, 2), "2524"),
            Make("stamp_duty_einvoice", current + "-Q1", year, 5, 31, "2521"),
            Make("stamp_duty_einvoice", current + "-Q2", year, 9, 30, "2522"),
            Make("stamp_duty_einvoice", current + "-Q3", year, 11, 30, "2523"),
        ]);
        return [.. deadlines.OrderBy(d => d.DueDate).ThenBy(d => d.Kind, StringComparer.Ordinal)];
    }

    /// <summary>Gets the first working day from a day.</summary>
    /// <param name="date">The day.</param>
    /// <returns>The day itself, or the next working one.</returns>
    public static DateOnly NextWorkingDay(DateOnly date)
    {
        while (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday || IsHoliday(date))
        {
            date = date.AddDays(1);
        }

        return date;
    }

    /// <summary>Tells whether a day is an Italian public holiday, Easter Monday included.</summary>
    /// <param name="date">The day.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    public static bool IsHoliday(DateOnly date) => Holidays.Contains((date.Month, date.Day)) || date == Easter(date.Year).AddDays(1);

    /// <summary>Gets Easter Sunday of a year.</summary>
    /// <param name="year">The year.</param>
    /// <returns>Easter Sunday.</returns>
    public static DateOnly Easter(int year)
    {
        var a = year % 19;
        var b = year / 100;
        var c = year % 100;
        var h = ((19 * a) + b - (b / 4) - ((b - ((b + 8) / 25) + 1) / 3) + 15) % 30;
        var l = (32 + (2 * (b % 4)) + (2 * (c / 4)) - h - (c % 4)) % 7;
        var m = (a + (11 * h) + (22 * l)) / 451;
        var n = h + l - (7 * m) + 114;
        return new DateOnly(year, n / 31, (n % 31) + 1);
    }

    private static F24Deadline Make(string kind, string period, int year, int month, int day, params string[] taxCodes) =>
        new(kind, period, NextWorkingDay(new DateOnly(year, month, day)), new DateOnly(year, month, day), taxCodes);
}
