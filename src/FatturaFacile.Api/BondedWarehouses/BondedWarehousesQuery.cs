// <copyright file="BondedWarehousesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Api.BondedWarehouses;

/// <summary>
/// Lenient reading of the list query strings.
/// </summary>
public static class BondedWarehousesQuery
{
    /// <summary>The page, from 1.</summary>
    /// <param name="value">The query value.</param>
    /// <returns>The page.</returns>
    public static int Page(string? value) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var page) ? Math.Clamp(page, 1, 1_000_000) : 1;

    /// <summary>The page size: 25 by default, at most 100.</summary>
    /// <param name="value">The query value.</param>
    /// <returns>The page size.</returns>
    public static int PerPage(string? value) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var size) ? Math.Clamp(size, 1, 100) : 25;

    /// <summary>A yes or no filter.</summary>
    /// <param name="value">The query value.</param>
    /// <returns>Null when the filter is not set.</returns>
    public static bool? Flag(string? value) =>
        string.IsNullOrEmpty(value) ? null : string.Equals(value, "1", StringComparison.Ordinal) || string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
}
