// <copyright file="InventoryMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Shared;

/// <summary>
/// The decimal arithmetic of the inventory module: quantities and costs have four decimals, values two, and everything rounds
/// half away from zero (the legacy "Quantity" helper).
/// </summary>
public static class InventoryMath
{
    /// <summary>
    /// Rounds a quantity or a unit cost to four decimals.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Quantity(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Rounds an amount or a share to two decimals.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Amount(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Values a quantity at a unit cost, with two decimals.
    /// </summary>
    /// <param name="quantity">The quantity.</param>
    /// <param name="unitCost">The unit cost.</param>
    /// <returns>The value.</returns>
    public static decimal ValueOf(decimal quantity, decimal unitCost) => Amount(Quantity(quantity) * Quantity(unitCost));
}
