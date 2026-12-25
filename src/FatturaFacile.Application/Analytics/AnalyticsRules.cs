// <copyright file="AnalyticsRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Analytics;

/// <summary>Rules shared by the analytics validators.</summary>
public static class AnalyticsRules
{
    /// <summary>Requires a "yyyy-MM-dd" date when a value is given.</summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="rule">The rule.</param>
    /// <returns>The rule options.</returns>
    public static IRuleBuilderOptions<T, string?> IsoDate<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(value => value is null || ReportPeriod.Parse(value) is not null)
            .WithMessage("The {PropertyName} field must match the format Y-m-d.");

    /// <summary>Requires a year between 2000 and 2100 when a value is given.</summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="rule">The rule.</param>
    /// <returns>The rule options.</returns>
    public static IRuleBuilderOptions<T, string?> Year<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(value => value is null || ParseYear(value) is >= 2000 and <= 2100)
            .WithMessage("The year field must be an integer between 2000 and 2100.");

    /// <summary>Reads a year.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The year, or <see langword="null"/>.</returns>
    public static int? ParseYear(string? value) =>
        int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var year) ? year : null;

    /// <summary>Whether a range is not inverted; missing or unreadable dates pass.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <returns><see langword="true"/> when in order.</returns>
    public static bool InOrder(string? from, string? to) =>
        ReportPeriod.Parse(from) is not { } start || ReportPeriod.Parse(to) is not { } end || start <= end;
}
