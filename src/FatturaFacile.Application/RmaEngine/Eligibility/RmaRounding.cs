// <copyright file="RmaRounding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Eligibility;

/// <summary>
/// The rounding of the quantities and prices of the RMA engine (Laravel "Decimal::round"): half away from zero.
/// </summary>
public static class RmaRounding
{
    /// <summary>
    /// Rounds to four decimals, the scale of quantities and unit prices.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Fourth(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Rounds to two decimals, the scale of amounts and rates.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Second(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Gets the price per unit after the line discount.
    /// </summary>
    /// <param name="unitPrice">The price per unit.</param>
    /// <param name="discountPercentage">The discount, in percent.</param>
    /// <returns>The net price per unit, to four decimals.</returns>
    public static decimal Net(decimal unitPrice, decimal discountPercentage) => Fourth(unitPrice * (1m - (discountPercentage / 100m)));
}
