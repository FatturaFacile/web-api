// <copyright file="DepreciationPeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.AssetManagement.Depreciation;

/// <summary>
/// A depreciation period parsed from its code: "2026-03" (monthly), "2026-Q1" (quarterly) or "2026" (yearly) (Laravel "DepreciationPeriod").
/// </summary>
/// <param name="Code">The period code.</param>
/// <param name="Type">The period type: monthly, quarterly or yearly.</param>
/// <param name="Start">The first day of the period.</param>
/// <param name="End">The last day of the period.</param>
/// <param name="Months">The months in the period.</param>
public sealed partial record DepreciationPeriod(string Code, string Type, DateOnly Start, DateOnly End, int Months)
{
    private const int MonthsInQuarter = 3;
    private const int MonthsInYear = 12;

    [GeneratedRegex("^(?<year>\\d{4})-(?<part>0[1-9]|1[0-2])$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 250)]
    private static partial Regex MonthlyCode { get; }

    [GeneratedRegex("^(?<year>\\d{4})-Q(?<part>[1-4])$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 250)]
    private static partial Regex QuarterlyCode { get; }

    [GeneratedRegex("^(?<year>\\d{4})$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 250)]
    private static partial Regex YearlyCode { get; }

    /// <summary>Parses a period code of the given type.</summary>
    /// <param name="code">The period code.</param>
    /// <param name="type">The period type.</param>
    /// <returns>The period, or <see langword="null"/> when the code does not match the type.</returns>
    public static DepreciationPeriod? TryParse(string code, string type)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(type);
        return type switch
        {
            "monthly" when MonthlyCode.Match(code) is { Success: true } monthly => Build(code, type, Number(monthly, "year"), Number(monthly, "part"), 1),
            "quarterly" when QuarterlyCode.Match(code) is { Success: true } quarterly => Build(code, type, Number(quarterly, "year"), ((Number(quarterly, "part") - 1) * MonthsInQuarter) + 1, MonthsInQuarter),
            "yearly" when YearlyCode.Match(code) is { Success: true } yearly => Build(code, type, Number(yearly, "year"), 1, MonthsInYear),
            _ => null,
        };
    }

    /// <summary>The period of the given type that contains a date; an unknown type means yearly.</summary>
    /// <param name="date">The date.</param>
    /// <param name="type">The period type.</param>
    /// <returns>The period.</returns>
    public static DepreciationPeriod Containing(DateOnly date, string type)
    {
        ArgumentNullException.ThrowIfNull(type);
        var year = date.Year.ToString("D4", CultureInfo.InvariantCulture);
        return type switch
        {
            "monthly" => Build(date.ToString("yyyy-MM", CultureInfo.InvariantCulture), type, date.Year, date.Month, 1),
            "quarterly" => Build(year + "-Q" + (((date.Month - 1) / MonthsInQuarter) + 1).ToString(CultureInfo.InvariantCulture), type, date.Year, ((date.Month - 1) / MonthsInQuarter * MonthsInQuarter) + 1, MonthsInQuarter),
            _ => Build(year, "yearly", date.Year, 1, MonthsInYear),
        };
    }

    /// <summary>The following period of the same type.</summary>
    /// <returns>The next period.</returns>
    public DepreciationPeriod Next() => Containing(End.AddDays(1), Type);

    /// <summary>Whether the period ends before a date.</summary>
    /// <param name="date">The date.</param>
    /// <returns><see langword="true"/> when the last day of the period precedes the date.</returns>
    public bool EndsBefore(DateOnly date) => End < date;

    /// <summary>Whether a date falls inside the period.</summary>
    /// <param name="date">The date.</param>
    /// <returns><see langword="true"/> when the date is between the first and the last day, both included.</returns>
    public bool Contains(DateOnly date) => date >= Start && date <= End;

    private static int Number(Match match, string group) => int.Parse(match.Groups[group].Value, NumberStyles.None, CultureInfo.InvariantCulture);

    private static DepreciationPeriod Build(string code, string type, int year, int month, int months)
    {
        var start = new DateOnly(year, month, 1);
        return new DepreciationPeriod(code, type, start, start.AddMonths(months).AddDays(-1), months);
    }
}
