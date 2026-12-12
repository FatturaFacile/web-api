// <copyright file="WarehouseUtilization.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Utilisation percentages of the capacity views.
/// </summary>
public static class WarehouseUtilization
{
    /// <summary>
    /// Gets the share of a limit that is in use.
    /// </summary>
    /// <param name="held">What is held.</param>
    /// <param name="limit">The declared limit.</param>
    /// <returns>The percentage with two decimals, or <see langword="null"/> when no limit is declared.</returns>
    public static decimal? Percent(decimal held, decimal? limit) =>
        limit is { } max && max > 0m ? Math.Round(held / max * 100m, 2, MidpointRounding.AwayFromZero) : null;

    /// <summary>
    /// Reads a figure that the capacity service formatted.
    /// </summary>
    /// <param name="value">The formatted figure.</param>
    /// <returns>The number.</returns>
    public static decimal Parse(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return decimal.Parse(value, CultureInfo.InvariantCulture);
    }
}
