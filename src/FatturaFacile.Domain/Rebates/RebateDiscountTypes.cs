// <copyright file="RebateDiscountTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// The kinds of discount of a trade promotion.
/// </summary>
public static class RebateDiscountTypes
{
    /// <summary>A percentage of the price, up to 100.</summary>
    public const string Percentage = "percentage";

    /// <summary>A fixed amount.</summary>
    public const string FixedAmount = "fixed_amount";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Percentage, FixedAmount];
}
