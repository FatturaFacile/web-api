// <copyright file="LandedCostTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The kinds of cost a landed cost document can carry and the methods that allocate it to the receipt lines.
/// </summary>
public static class LandedCostTypes
{
    /// <summary>
    /// The allocation by received value at cost.
    /// </summary>
    public const string ByValue = "value";

    /// <summary>
    /// The allocation by the weight of the accepted goods.
    /// </summary>
    public const string ByWeight = "weight";

    /// <summary>
    /// The allocation by accepted quantity.
    /// </summary>
    public const string ByQuantity = "quantity";

    /// <summary>
    /// Gets the cost types (Laravel "LandedCostService::CostTypes").
    /// </summary>
    public static IReadOnlyList<string> CostTypes { get; } = ["freight", "duty", "insurance", "handling", "other"];

    /// <summary>
    /// Gets the allocation methods (Laravel "LandedCostService::Methods").
    /// </summary>
    public static IReadOnlyList<string> Methods { get; } = [ByValue, ByWeight, ByQuantity];
}
