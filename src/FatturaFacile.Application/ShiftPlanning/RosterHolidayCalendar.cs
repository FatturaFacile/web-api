// <copyright file="RosterHolidayCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ShiftPlanning;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The national public holidays that attract a supplement in the roster: the federal ones for Switzerland, the national ones for Italy.</summary>
public static class RosterHolidayCalendar
{
    /// <summary>Tells whether a local day is a public holiday of a jurisdiction.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="day">The local day.</param>
    /// <returns>True for a public holiday.</returns>
    public static bool IsHoliday(string jurisdiction, DateOnly day) => Holidays(jurisdiction, day.Year).Contains(day);

    /// <summary>Lists the public holidays of a year.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="year">The year.</param>
    /// <returns>The holidays.</returns>
    public static IReadOnlyList<DateOnly> Holidays(string jurisdiction, int year)
    {
        var easter = EasterSunday(year);
        return string.Equals(jurisdiction, RosterJurisdictions.Italy, StringComparison.Ordinal) ? ItalianHolidays(year, easter) : SwissHolidays(year, easter);
    }

    /// <summary>Computes Easter Sunday of a year (Gregorian calendar).</summary>
    /// <param name="year">The year.</param>
    /// <returns>The day.</returns>
    public static DateOnly EasterSunday(int year)
    {
        var a = year % 19;
        var b = year / 100;
        var c = year % 100;
        var d = b / 4;
        var e = b % 4;
        var f = (b + 8) / 25;
        var g = (b - f + 1) / 3;
        var h = ((19 * a) + b - d - g + 15) % 30;
        var i = c / 4;
        var k = c % 4;
        var l = (32 + (2 * e) + (2 * i) - h - k) % 7;
        var m = (a + (11 * h) + (22 * l)) / 451;
        var month = (h + l - (7 * m) + 114) / 31;
        var day = ((h + l - (7 * m) + 114) % 31) + 1;
        return new DateOnly(year, month, day);
    }

    private static List<DateOnly> ItalianHolidays(int year, DateOnly easter) =>
    [
        new(year, 1, 1), new(year, 1, 6), easter.AddDays(1), new(year, 4, 25), new(year, 5, 1), new(year, 6, 2),
        new(year, 8, 15), new(year, 11, 1), new(year, 12, 8), new(year, 12, 25), new(year, 12, 26),
    ];

    private static List<DateOnly> SwissHolidays(int year, DateOnly easter) =>
    [
        new(year, 1, 1), easter.AddDays(-2), easter.AddDays(1), easter.AddDays(39),
        easter.AddDays(50), new(year, 8, 1), new(year, 12, 25), new(year, 12, 26),
    ];
}
