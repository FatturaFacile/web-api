// <copyright file="HolidayCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CertifiedMail;

/// <summary>
/// Public holidays that move a statutory term ending on one of them (art. 155 c.p.c. and art. 31 SchKG).
/// </summary>
public static class HolidayCalendar
{
    /// <summary>Whether a date is a working day of the jurisdiction.</summary>
    /// <param name="jurisdiction">IT or CH.</param>
    /// <param name="date">The date.</param>
    /// <returns>True unless a weekend or a holiday.</returns>
    public static bool IsWorkingDay(string jurisdiction, DateOnly date) =>
        date.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday) && !Holidays(jurisdiction, date.Year).Contains(date);

    /// <summary>The date itself when it is a working day, otherwise the next working day.</summary>
    /// <param name="jurisdiction">IT or CH.</param>
    /// <param name="date">The date.</param>
    /// <returns>The working day.</returns>
    public static DateOnly RollForward(string jurisdiction, DateOnly date)
    {
        while (!IsWorkingDay(jurisdiction, date))
        {
            date = date.AddDays(1);
        }

        return date;
    }

    private static HashSet<DateOnly> Holidays(string jurisdiction, int year)
    {
        var easter = Easter(year);
        return string.Equals(jurisdiction, CertifiedMailVocabulary.Switzerland, StringComparison.Ordinal)
            ? [new(year, 1, 1), easter.AddDays(-2), easter.AddDays(1), easter.AddDays(39), easter.AddDays(50), new(year, 8, 1), new(year, 12, 25), new(year, 12, 26)]
            : [new(year, 1, 1), new(year, 1, 6), easter.AddDays(1), new(year, 4, 25), new(year, 5, 1), new(year, 6, 2), new(year, 8, 15), new(year, 11, 1), new(year, 12, 8), new(year, 12, 25), new(year, 12, 26)];
    }

    private static DateOnly Easter(int year)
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
}
