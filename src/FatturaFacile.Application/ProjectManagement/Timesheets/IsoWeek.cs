// <copyright file="IsoWeek.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>An ISO 8601 week, written 2026-W49.</summary>
/// <param name="Start">The Monday.</param>
public readonly record struct IsoWeek(DateOnly Start)
{
    /// <summary>Gets the Sunday.</summary>
    public DateOnly End => Start.AddDays(6);

    /// <summary>Reads a week.</summary>
    /// <param name="value">The text.</param>
    /// <param name="week">The week.</param>
    /// <returns>Whether the text names an existing week.</returns>
    public static bool TryParse(string? value, out IsoWeek week)
    {
        week = default;
        if (value is not { Length: 8 } || value.AsSpan(4, 2) is not "-W")
        {
            return false;
        }

        if (!int.TryParse(value.AsSpan(0, 4), NumberStyles.None, CultureInfo.InvariantCulture, out var year)
            || !int.TryParse(value.AsSpan(6, 2), NumberStyles.None, CultureInfo.InvariantCulture, out var number))
        {
            return false;
        }

        if (year < 1900 || year > 9000 || number < 1 || number > ISOWeek.GetWeeksInYear(year))
        {
            return false;
        }

        week = new IsoWeek(DateOnly.FromDateTime(ISOWeek.ToDateTime(year, number, DayOfWeek.Monday)));
        return true;
    }

    /// <summary>Reads a week that validation has accepted.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The week.</returns>
    /// <exception cref="FormatException">The text is not a week.</exception>
    public static IsoWeek Parse(string? value) =>
        TryParse(value, out var week) ? week : throw new FormatException("Invalid ISO week.");

    /// <summary>Finds the week of a date.</summary>
    /// <param name="date">The date.</param>
    /// <returns>The week.</returns>
    public static IsoWeek From(DateOnly date) => new(date.AddDays(-(((int)date.DayOfWeek + 6) % 7)));

    /// <summary>Lists the seven dates, Monday first.</summary>
    /// <returns>The dates.</returns>
    public IReadOnlyList<DateOnly> Dates()
    {
        var start = Start;
        return [.. Enumerable.Range(0, 7).Select(start.AddDays)];
    }

    /// <summary>Finds the week before this one.</summary>
    /// <returns>The week.</returns>
    public IsoWeek Previous() => new(Start.AddDays(-7));

    /// <summary>Tells whether a date belongs to the week.</summary>
    /// <param name="date">The date.</param>
    /// <returns>Whether it does.</returns>
    public bool Contains(DateOnly date) => date >= Start && date <= End;

    /// <inheritdoc/>
    public override string ToString()
    {
        var monday = Start.ToDateTime(TimeOnly.MinValue);
        return string.Create(CultureInfo.InvariantCulture, $"{ISOWeek.GetYear(monday):0000}-W{ISOWeek.GetWeekOfYear(monday):00}");
    }
}
