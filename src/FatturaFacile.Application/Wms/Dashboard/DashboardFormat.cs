// <copyright file="DashboardFormat.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// Writes the numbers and the dates of the dashboard the way the Laravel API does.
/// </summary>
public static class DashboardFormat
{
    /// <summary>Writes a quantity with four decimals.</summary>
    /// <param name="value">The quantity.</param>
    /// <returns>The text ("12.5000").</returns>
    public static string Quantity(decimal value) => Fixed(value, 4);

    /// <summary>Writes a number with two decimals.</summary>
    /// <param name="value">The number.</param>
    /// <returns>The text ("12.50").</returns>
    public static string TwoDecimals(decimal value) => Fixed(value, 2);

    /// <summary>Writes a date as "yyyy-MM-dd".</summary>
    /// <param name="value">The date.</param>
    /// <returns>The text.</returns>
    public static string Day(DateOnly value) => value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string Fixed(decimal value, int decimals) =>
        Math.Round(value, decimals, MidpointRounding.AwayFromZero).ToString("F" + decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
}
