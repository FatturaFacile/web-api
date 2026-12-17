// <copyright file="ProductionAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionOrders.Common;

/// <summary>Rounding of manufacturing quantities and amounts.</summary>
public static class ProductionAmounts
{
    /// <summary>Rounds money to cents.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>Rounds a quantity to four decimals.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Quantity(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    /// <summary>Rounds a unit cost to six decimals.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal UnitCost(decimal value) => Math.Round(value, 6, MidpointRounding.AwayFromZero);

    /// <summary>A short random suffix of a document number.</summary>
    /// <param name="prefix">The prefix.</param>
    /// <param name="at">The instant.</param>
    /// <returns>The number.</returns>
    public static string Number(string prefix, DateTime at) =>
        string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{prefix}-{at:yyyyMMdd}-{Guid.NewGuid().ToString("N")[^6..].ToUpperInvariant()}");
}
