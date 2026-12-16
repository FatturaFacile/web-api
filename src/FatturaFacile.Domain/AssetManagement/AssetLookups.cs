// <copyright file="AssetLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>The closed lists of the asset management module (Laravel form requests of the "AssetManagement" module).</summary>
public static class AssetLookups
{
    /// <summary>Gets the asset types of a category.</summary>
    public static IReadOnlyList<string> AssetTypes { get; } = ["tangible", "intangible", "financial", "real_estate", "right_of_use"];

    /// <summary>Gets the depreciation methods a category can preset.</summary>
    public static IReadOnlyList<string> DepreciationMethods { get; } = ["straight_line", "declining_balance", "double_declining_balance", "units_of_production"];

    /// <summary>Gets the pro rata conventions of the first year.</summary>
    public static IReadOnlyList<string> ProRataConventions { get; } = ["full", "monthly", "daily", "half_year"];

    /// <summary>Gets the criticality levels of an asset class.</summary>
    public static IReadOnlyList<string> Criticalities { get; } = ["low", "medium", "high", "mission_critical"];

    /// <summary>Gets the types of a location.</summary>
    public static IReadOnlyList<string> LocationTypes { get; } = ["facility", "building", "floor", "room", "yard", "mobile", "project_site"];

    /// <summary>Gets the physical conditions of an asset a user can set.</summary>
    public static IReadOnlyList<string> Conditions { get; } = ["new", "excellent", "good", "fair", "poor", "damaged"];

    /// <summary>Gets the fiscal jurisdictions: Switzerland (AFC/ESTV) and Italy (D.M. 31/12/1988).</summary>
    public static IReadOnlyList<string> Jurisdictions { get; } = ["CH", "IT"];

    /// <summary>Gets the Italian incentive regimes of an asset.</summary>
    public static IReadOnlyList<string> IncentiveRegimes { get; } =
    [
        "none",
        "super_ammortamento",
        "iper_ammortamento",
        "transition_4_0_tangible",
        "transition_4_0_intangible",
        "transition_5_0",
    ];

    /// <summary>Gets the depreciation methods a capitalization can choose.</summary>
    public static IReadOnlyList<string> CapitalizationMethods { get; } = DepreciationMethods;

    /// <summary>Gets the depreciation methods a book can use.</summary>
    public static IReadOnlyList<string> BookMethods { get; } = [.. DepreciationMethods, "immediate_expensing"];

    /// <summary>Gets the fiscal regimes of a book.</summary>
    public static IReadOnlyList<string> FiscalRegimes { get; } = ["civil_linear", "ch_afc_degressive", "ch_afc_linear", "ch_afc_immediate", "it_dm_1988"];

    /// <summary>Gets the kinds of disposal.</summary>
    public static IReadOnlyList<string> DisposalTypes { get; } = ["sale", "scrap", "retirement", "donation", "theft_loss"];

    /// <summary>Gets the kinds of valuation a user can record.</summary>
    public static IReadOnlyList<string> ValuationTypes { get; } = ["revaluation", "impairment"];

    /// <summary>Gets the period types of a depreciation schedule.</summary>
    public static IReadOnlyList<string> PeriodTypes { get; } = ["monthly", "quarterly", "yearly"];

    /// <summary>Gets the purchase documents an asset can be registered from.</summary>
    public static IReadOnlyList<string> AcquisitionSources { get; } = [AssetSourceTypes.PassiveInvoiceLine, AssetSourceTypes.PurchaseOrderItem];
}
