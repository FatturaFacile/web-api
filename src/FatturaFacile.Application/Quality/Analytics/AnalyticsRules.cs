// <copyright file="AnalyticsRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quality.Analytics;

/// <summary>Reads the query strings of the quality analytics.</summary>
public static class AnalyticsRules
{
    private const string DayFormat = "yyyy-MM-dd";

    /// <summary>Reads an identifier.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The identifier, or <see langword="null"/>.</returns>
    public static Guid? Id(string? value) => Guid.TryParse(value, out var id) ? id : null;

    /// <summary>Reads a day written as yyyy-MM-dd.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The day, or <see langword="null"/>.</returns>
    public static DateOnly? Day(string? value) =>
        DateOnly.TryParseExact(value, DayFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    /// <summary>Checks the period and the optional identifiers.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    public static void Period(ICollection<ValidationFailure> failures, string? from, string? to)
    {
        Readable(failures, "from", from, Day(from) is not null, "date");
        Readable(failures, "to", to, Day(to) is not null, "date");
        if (Day(from) is { } first && Day(to) is { } last && last < first)
        {
            ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
        }
    }

    /// <summary>Checks that a sent value could be read.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The text.</param>
    /// <param name="read">Whether it could be read.</param>
    /// <param name="kind">What it should be.</param>
    public static void Readable(ICollection<ValidationFailure> failures, string field, string? value, bool read, string kind)
    {
        if (value is not null && !read)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a valid {kind}.");
        }
    }
}
