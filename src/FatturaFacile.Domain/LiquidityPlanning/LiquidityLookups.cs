// <copyright file="LiquidityLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.LiquidityPlanning;

/// <summary>The closed lists of the liquidity planning module (Laravel "ForecastManualItem" constants and form rules).</summary>
public static class LiquidityLookups
{
    /// <summary>Gets the reliability tiers of a forecast item, from the safest.</summary>
    public static IReadOnlyList<string> Tiers { get; } = ["certain", "probable", "estimated"];

    /// <summary>Gets the directions of a forecast item.</summary>
    public static IReadOnlyList<string> Directions { get; } = ["inflow", "outflow"];

    /// <summary>Gets how often a manual forecast item repeats.</summary>
    public static IReadOnlyList<string> Frequencies { get; } = ["once", "weekly", "monthly", "quarterly", "yearly"];

    /// <summary>Gets the categories of a forecast item.</summary>
    public static IReadOnlyList<string> Categories { get; } =
    [
        "receivable",
        "payable",
        "sales_order",
        "purchase_order",
        "recurring_contract",
        "lease",
        "payroll",
        "tax",
        "capex",
        "debt_principal",
        "debt_interest",
        "other",
    ];

    /// <summary>Gets the jurisdictions of the capital rules: Switzerland (CO 725) and Italy (Art. 2446/2447 c.c.).</summary>
    public static IReadOnlyList<string> Jurisdictions { get; } = ["CH", "IT"];
}
