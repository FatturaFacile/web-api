// <copyright file="ResponsibilityCenterVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ResponsibilityCenters;

/// <summary>The codes of the responsibility center accounting.</summary>
public static class ResponsibilityCenterVocabulary
{
    /// <summary>A cost center.</summary>
    public const string Cost = "COST";

    /// <summary>A revenue center.</summary>
    public const string Revenue = "REVENUE";

    /// <summary>A profit center.</summary>
    public const string Profit = "PROFIT";

    /// <summary>An investment center.</summary>
    public const string Investment = "INVESTMENT";

    /// <summary>Transfers at standard cost.</summary>
    public const string StandardCost = "STANDARD_COST";

    /// <summary>Transfers at an agreed price per unit.</summary>
    public const string TransferPrice = "TRANSFER_PRICE";

    /// <summary>Transfers at standard cost plus a mark-up.</summary>
    public const string CostPlus = "COST_PLUS";

    /// <summary>Gets the center types.</summary>
    public static IReadOnlyList<string> CenterTypes { get; } = [Cost, Revenue, Profit, Investment];

    /// <summary>Gets the pricing rules.</summary>
    public static IReadOnlyList<string> PricingRules { get; } = [StandardCost, TransferPrice, CostPlus];

    /// <summary>Gets the currencies.</summary>
    public static IReadOnlyList<string> Currencies { get; } = ["CHF", "EUR"];
}
