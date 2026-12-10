// <copyright file="PriceModifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// A fixed or percentage change of the parent price applied to generated variants.
/// </summary>
/// <param name="Type">The modifier type: "fixed" (an amount added to the price) or "percent".</param>
/// <param name="Value">The amount or the percentage; negative values lower the price.</param>
public sealed record PriceModifier(string? Type, decimal? Value)
{
    /// <summary>
    /// The type of a modifier that adds an amount.
    /// </summary>
    public const string FixedType = "fixed";

    /// <summary>
    /// The type of a modifier that adds a percentage.
    /// </summary>
    public const string PercentType = "percent";
}
