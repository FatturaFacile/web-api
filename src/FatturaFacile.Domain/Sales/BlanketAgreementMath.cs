// <copyright file="BlanketAgreementMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The decimal arithmetic of the blanket agreements. Laravel computes with "bcmath", which truncates instead of rounding, so
/// the scale is cut the same way.
/// </summary>
public static class BlanketAgreementMath
{
    /// <summary>
    /// The scale of the quantities and amounts.
    /// </summary>
    public const int AmountScale = 4;

    private const int RatioScale = 6;
    private const decimal Hundred = 100m;

    /// <summary>
    /// Cuts a value to the scale of the quantities and amounts (no rounding).
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The value with four decimals.</returns>
    public static decimal Truncate(decimal value) => Math.Round(value, AmountScale, MidpointRounding.ToZero);

    /// <summary>
    /// Computes the price of a unit after the discount percentage.
    /// </summary>
    /// <param name="unitPrice">The unit price.</param>
    /// <param name="discountPercent">The discount percentage.</param>
    /// <returns>The net unit price.</returns>
    public static decimal NetUnitPrice(decimal unitPrice, decimal discountPercent) =>
        Truncate(unitPrice * (1m - Math.Round(discountPercent / Hundred, RatioScale, MidpointRounding.ToZero)));

    /// <summary>
    /// Computes the factor a release may reach over the committed balance (one plus the tolerance).
    /// </summary>
    /// <param name="tolerancePercent">The over-release tolerance percentage.</param>
    /// <returns>The factor.</returns>
    public static decimal ToleranceFactor(decimal tolerancePercent) =>
        1m + Math.Round(tolerancePercent / Hundred, RatioScale, MidpointRounding.ToZero);

    /// <summary>
    /// Computes the share of a total, as a percentage with two decimals.
    /// </summary>
    /// <param name="part">The part.</param>
    /// <param name="total">The total.</param>
    /// <returns>The percentage, zero when the total is not positive.</returns>
    public static decimal Percentage(decimal part, decimal total) =>
        total > 0m ? Math.Round(Math.Round(part / total, RatioScale, MidpointRounding.ToZero) * Hundred, 2, MidpointRounding.ToZero) : 0m;

    /// <summary>
    /// Floors a value at zero.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The value, or zero when it is negative.</returns>
    public static decimal FloorZero(decimal value) => value < 0m ? 0m : value;
}
