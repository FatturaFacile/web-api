// <copyright file="LotTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The group totals of the lots, after the share of the parties.</summary>
public sealed record LotTotalsDto
{
    /// <summary>Gets the unrealized profit.</summary>
    public string Upi { get; init; } = string.Empty;

    /// <summary>Gets the deferred tax asset.</summary>
    public string Dta { get; init; } = string.Empty;

    /// <summary>Gets the unrealized profit in stocks.</summary>
    public string InventoryUpi { get; init; } = string.Empty;

    /// <summary>Gets the unrealized profit in fixed assets.</summary>
    public string FixedAssetUpi { get; init; } = string.Empty;

    /// <summary>Gets the reversed depreciation.</summary>
    public string DepreciationAdjustment { get; init; } = string.Empty;
}
