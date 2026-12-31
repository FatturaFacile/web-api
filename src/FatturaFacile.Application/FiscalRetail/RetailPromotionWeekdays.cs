// <copyright file="RetailPromotionWeekdays.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The stored form of the weekdays of a promotion.</summary>
public static class RetailPromotionWeekdays
{
    /// <summary>Writes the weekdays as stored.</summary>
    /// <param name="days">The ISO weekdays.</param>
    /// <returns>The comma separated list.</returns>
    public static string Format(IEnumerable<int>? days) =>
        string.Join(',', (days ?? []).Order().Select(d => d.ToString(CultureInfo.InvariantCulture)));

    /// <summary>Reads the stored weekdays.</summary>
    /// <param name="stored">The comma separated list.</param>
    /// <returns>The ISO weekdays.</returns>
    public static IReadOnlyList<int> Parse(string? stored) =>
        [.. (stored ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries).Select(d => int.Parse(d, CultureInfo.InvariantCulture))];
}
