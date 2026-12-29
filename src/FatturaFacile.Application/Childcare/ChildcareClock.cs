// <copyright file="ChildcareClock.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Childcare;

/// <summary>The date and time formats of the childcare records.</summary>
public static class ChildcareClock
{
    /// <summary>The format of a time of day.</summary>
    public const string TimeFormat = "HH:mm";

    /// <summary>The format of a month.</summary>
    public const string MonthFormat = "yyyy-MM";

    /// <summary>Reads a moment; a value without offset is taken as UTC.</summary>
    /// <param name="value">The text.</param>
    /// <param name="moment">The moment read.</param>
    /// <returns>Whether the text is a moment.</returns>
    public static bool TryParseMoment(string? value, out DateTimeOffset moment) =>
        DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out moment);

    /// <summary>Reads a time of day written as HH:mm.</summary>
    /// <param name="value">The text.</param>
    /// <param name="time">The time read.</param>
    /// <returns>Whether the text is a time.</returns>
    public static bool TryParseTime(string? value, out TimeOnly time) =>
        TimeOnly.TryParseExact(value, TimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out time);

    /// <summary>Reads a month written as yyyy-MM.</summary>
    /// <param name="value">The text.</param>
    /// <param name="first">The first day of the month.</param>
    /// <returns>Whether the text is a month.</returns>
    public static bool TryParseMonth(string? value, out DateOnly first) =>
        DateOnly.TryParseExact(value, MonthFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out first);

    /// <summary>Writes the time of a stored instant.</summary>
    /// <param name="instant">The instant.</param>
    /// <returns>HH:mm, or null.</returns>
    public static string? TimeOfDay(DateTime? instant) => instant?.ToString(TimeFormat, CultureInfo.InvariantCulture);
}
