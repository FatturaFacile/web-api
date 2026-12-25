// <copyright file="ReportPeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Application.Analytics;

/// <summary>A reporting period and how it is compared.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="Compare">The comparison.</param>
public sealed record ReportPeriod(DateOnly From, DateOnly To, string Compare = AnalyticsVocabulary.CompareNone)
{
    /// <summary>The longest period of one request, in days.</summary>
    public const int MaxDays = 366;

    /// <summary>Builds a checked period.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="compare">The comparison.</param>
    /// <param name="field">The field the refusal names.</param>
    /// <returns>The period.</returns>
    /// <exception cref="RequestValidationException">When the dates are inverted or the period is too long.</exception>
    public static ReportPeriod Create(DateOnly from, DateOnly to, string? compare, string field = "to")
    {
        return (to.DayNumber - from.DayNumber) switch
        {
            < 0 => throw RequestValidationException.ForField(field, "The start of the period is after its end."),
            > MaxDays => throw RequestValidationException.ForField(field, "The period cannot be longer than 366 days."),
            _ => new ReportPeriod(from, to, compare ?? AnalyticsVocabulary.CompareNone),
        };
    }

    /// <summary>Builds the period of a request: the month up to today unless dates are given.</summary>
    /// <param name="from">The first day as sent (already validated).</param>
    /// <param name="to">The last day as sent (already validated).</param>
    /// <param name="compare">The comparison.</param>
    /// <param name="today">The date of the company.</param>
    /// <returns>The period.</returns>
    public static ReportPeriod Resolve(string? from, string? to, string? compare, DateOnly today)
    {
        var start = Parse(from);
        var end = Parse(to) ?? (start is { } first ? EndOfMonth(first) : today);
        return Create(start ?? StartOfMonth(end), end, compare);
    }

    /// <summary>Reads a "yyyy-MM-dd" date.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The date, or <see langword="null"/> when absent or not a date.</returns>
    public static DateOnly? Parse(string? text) =>
        DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;

    /// <summary>The first day of a month.</summary>
    /// <param name="date">A day of the month.</param>
    /// <returns>The first day.</returns>
    public static DateOnly StartOfMonth(DateOnly date) => new(date.Year, date.Month, 1);

    /// <summary>The last day of a month.</summary>
    /// <param name="date">A day of the month.</param>
    /// <returns>The last day.</returns>
    public static DateOnly EndOfMonth(DateOnly date) => StartOfMonth(date).AddMonths(1).AddDays(-1);

    /// <summary>Gets the period compared with.</summary>
    /// <returns>The period, or <see langword="null"/> without a comparison.</returns>
    public ReportPeriod? Comparison() => Compare switch
    {
        AnalyticsVocabulary.ComparePreviousYear => new ReportPeriod(From.AddYears(-1), To.AddYears(-1)),
        AnalyticsVocabulary.ComparePreviousPeriod => new ReportPeriod(From.AddDays(-(To.DayNumber - From.DayNumber + 1)), From.AddDays(-1)),
        _ => null,
    };

    /// <summary>Gets the dates of the period.</summary>
    /// <returns>The dates.</returns>
    public PeriodDto ToDto() => new(From, To);
}
