// <copyright file="TargetCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The TARGET business days the SEPA schemes settle on.</summary>
public static class TargetCalendar
{
    /// <summary>Whether a bank settles on the date: no weekend, 1 January, Good Friday, Easter Monday, 1 May, 25 or 26 December.</summary>
    /// <param name="date">The date.</param>
    /// <returns>True on a business day.</returns>
    public static bool IsBusinessDay(DateOnly date)
    {
        if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday || (date.Month, date.Day) is (1, 1) or (5, 1) or (12, 25) or (12, 26))
        {
            return false;
        }

        var easter = Easter(date.Year);
        return date != easter.AddDays(-2) && date != easter.AddDays(1);
    }

    /// <summary>The business day that comes <paramref name="days"/> business days after a date.</summary>
    /// <param name="from">The start.</param>
    /// <param name="days">The number of business days.</param>
    /// <returns>The date.</returns>
    public static DateOnly AddBusinessDays(DateOnly from, int days)
    {
        var date = from;
        while (days > 0)
        {
            date = date.AddDays(1);
            if (IsBusinessDay(date))
            {
                days--;
            }
        }

        return date;
    }

    /// <summary>Easter Sunday of a year (Meeus/Jones/Butcher).</summary>
    /// <param name="year">The year.</param>
    /// <returns>The date.</returns>
    public static DateOnly Easter(int year)
    {
        var a = year % 19;
        var b = year / 100;
        var c = year % 100;
        var h = ((19 * a) + b - (b / 4) - ((b - ((b + 8) / 25) + 1) / 3) + 15) % 30;
        var l = (32 + (2 * (b % 4)) + (2 * (c / 4)) - h - (c % 4)) % 7;
        var m = (a + (11 * h) + (22 * l)) / 451;
        var month = (h + l - (7 * m) + 114) / 31;
        var day = ((h + l - (7 * m) + 114) % 31) + 1;
        return new DateOnly(year, month, day);
    }
}
