// <copyright file="BudgetNumbers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.Application.Budgeting.Common;

/// <summary>How the figures of the budgets are rounded, written and stored.</summary>
public static class BudgetNumbers
{
    /// <summary>Writes an amount with two decimals.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text.</returns>
    public static string Amount(decimal value) => value.ToString("F2", CultureInfo.InvariantCulture);

    /// <summary>Writes an optional quantity with three decimals.</summary>
    /// <param name="value">The quantity.</param>
    /// <returns>The text, or null.</returns>
    public static string? Quantity(decimal? value) => value?.ToString("F3", CultureInfo.InvariantCulture);

    /// <summary>Writes an optional price with four decimals.</summary>
    /// <param name="value">The price.</param>
    /// <returns>The text, or null.</returns>
    public static string? Price(decimal? value) => value?.ToString("F4", CultureInfo.InvariantCulture);

    /// <summary>Rounds half away from zero, as the database columns of Laravel do.</summary>
    /// <param name="value">The value.</param>
    /// <param name="decimals">The decimals.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(decimal value, int decimals) => Math.Round(value, decimals, MidpointRounding.AwayFromZero);

    /// <summary>Reads a stored list of numbers.</summary>
    /// <param name="json">The JSON array.</param>
    /// <returns>The numbers, or null when nothing is stored.</returns>
    public static IReadOnlyList<decimal>? ReadList(string? json) => string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<decimal[]>(json);

    /// <summary>Writes a list of numbers for storage.</summary>
    /// <param name="values">The numbers.</param>
    /// <returns>The JSON array, or null.</returns>
    public static string? WriteList(IReadOnlyList<decimal>? values) => values is null ? null : JsonSerializer.Serialize(values);
}
