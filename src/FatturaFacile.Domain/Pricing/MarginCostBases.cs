// <copyright file="MarginCostBases.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Pricing;

/// <summary>
/// The cost a margin is computed against.
/// </summary>
public static class MarginCostBases
{
    /// <summary>The last purchase cost of the product.</summary>
    public const string LastPurchaseCost = "LAST_PURCHASE_COST";

    /// <summary>The average cost of the product.</summary>
    public const string AverageCost = "AVERAGE_COST";

    /// <summary>Gets every cost basis.</summary>
    public static IReadOnlyList<string> All { get; } = [LastPurchaseCost, AverageCost];

    /// <summary>
    /// Determines whether a cost basis is supported.
    /// </summary>
    /// <param name="basis">The cost basis.</param>
    /// <returns><see langword="true"/> when supported.</returns>
    public static bool IsValid(string? basis) => basis is not null && All.Contains(basis, StringComparer.Ordinal);
}
