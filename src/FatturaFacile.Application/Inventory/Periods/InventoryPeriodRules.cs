// <copyright file="InventoryPeriodRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// The rules about the period of an inventory closing: a calendar month written "YYYY-MM".
/// </summary>
public static partial class InventoryPeriodRules
{
    /// <summary>
    /// The statuses a closing can be filtered by.
    /// </summary>
    public static readonly IReadOnlyList<string> Statuses = ["closed", "reopened"];

    [GeneratedRegex(@"^\d{4}-(0[1-9]|1[0-2])$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex PeriodPattern { get; }

    /// <summary>
    /// Tells whether a text is a valid period.
    /// </summary>
    /// <param name="period">The text.</param>
    /// <returns><see langword="true"/> when it is a month in the format YYYY-MM.</returns>
    public static bool IsValid(string? period) => period is not null && PeriodPattern.IsMatch(period);

    /// <summary>
    /// Gets the first and the last day of a period.
    /// </summary>
    /// <param name="period">The period, already validated.</param>
    /// <returns>The first and the last day.</returns>
    public static (DateOnly Start, DateOnly End) Bounds(string period)
    {
        ArgumentNullException.ThrowIfNull(period);
        var year = int.Parse(period.AsSpan(0, 4), NumberStyles.None, CultureInfo.InvariantCulture);
        var month = int.Parse(period.AsSpan(5, 2), NumberStyles.None, CultureInfo.InvariantCulture);
        var start = new DateOnly(year, month, 1);
        return (start, start.AddMonths(1).AddDays(-1));
    }
}
