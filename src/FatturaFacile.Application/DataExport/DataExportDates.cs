// <copyright file="DataExportDates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.DataExport;

namespace FatturaFacile.Application.DataExport;

/// <summary>The dates and periods of the exports.</summary>
public static class DataExportDates
{
    /// <summary>Reads a yyyy-MM-dd day.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The day, or null when absent or malformed.</returns>
    public static DateOnly? Parse(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    /// <summary>Whether a text is absent or a valid day.</summary>
    /// <param name="value">The text.</param>
    /// <returns>True when acceptable.</returns>
    public static bool IsDayOrEmpty(string? value) => string.IsNullOrEmpty(value) || Parse(value) is not null;

    /// <summary>Whether a period fits in one accountant archive: at most one year.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <returns>True when it fits.</returns>
    public static bool FitsOneYear(DateOnly from, DateOnly to) => to >= from && (from.Year == DateOnly.MaxValue.Year || to < from.AddYears(1));

    /// <summary>The days a scheduled period covers.</summary>
    /// <param name="period">The period.</param>
    /// <param name="today">The day of the run.</param>
    /// <returns>The first and last day, null when unlimited.</returns>
    public static (DateOnly? From, DateOnly? To) RangeOf(string period, DateOnly today)
    {
        var month = new DateOnly(today.Year, today.Month, 1);
        return period switch
        {
            DataExportPeriods.PreviousMonth => (month.AddMonths(-1), month.AddDays(-1)),
            DataExportPeriods.YearToDate => (new DateOnly(today.Year, 1, 1), today),
            _ => (null, null),
        };
    }

    /// <summary>The day of the run after this one.</summary>
    /// <param name="frequency">The frequency.</param>
    /// <param name="today">The day of the run.</param>
    /// <returns>The next day.</returns>
    public static DateOnly Next(string frequency, DateOnly today) => frequency switch
    {
        DataExportFrequencies.Weekly => today.AddDays(7),
        DataExportFrequencies.Monthly => today.AddMonths(1),
        _ => today.AddDays(1),
    };
}
