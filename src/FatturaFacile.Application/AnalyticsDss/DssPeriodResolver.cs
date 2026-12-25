// <copyright file="DssPeriodResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Turns a validated input into the resolved filter: CHF, year to date and prior year by default.</summary>
public static class DssPeriodResolver
{
    /// <summary>The date format of the filter.</summary>
    public const string DateFormat = "yyyy-MM-dd";

    private const int MonthsPerQuarter = 3;

    /// <summary>Resolves the filter.</summary>
    /// <param name="input">The validated input.</param>
    /// <param name="today">The day used when no reference day is sent.</param>
    /// <returns>The filter.</returns>
    public static DssFilter Resolve(DssFilterInput input, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(input);
        var asOf = Parse(input.AsOf) ?? today;
        var preset = input.PeriodPreset ?? DssVocabulary.YearToDate;
        var monthStart = new DateOnly(asOf.Year, asOf.Month, 1);
        var (from, to) = preset switch
        {
            "MTD" => (monthStart, asOf),
            "QTD" => (new DateOnly(asOf.Year, ((asOf.Month - 1) / MonthsPerQuarter * MonthsPerQuarter) + 1, 1), asOf),
            "L12M" => (asOf.AddMonths(-12).AddDays(1), asOf),
            DssVocabulary.Custom => (Parse(input.DateFrom) ?? monthStart, Parse(input.DateTo) ?? asOf),
            _ => (new DateOnly(asOf.Year, 1, 1), asOf),
        };

        return new DssFilter(
            input.Currency ?? DssVocabulary.Chf,
            preset,
            input.ComparisonBaseline ?? DssVocabulary.PriorYear,
            from,
            to,
            Ids(input.LegalEntityIds),
            Ids(input.CostCenterIds));
    }

    /// <summary>Parses a day of the filter.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The day, or <see langword="null"/> when it is not one.</returns>
    public static DateOnly? Parse(string? value) =>
        DateOnly.TryParseExact(value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    private static List<Guid> Ids(IReadOnlyList<string> values)
    {
        List<Guid> ids = [];
        foreach (var value in values)
        {
            if (Guid.TryParse(value, out var id))
            {
                ids.Add(id);
            }
        }

        return ids;
    }
}
