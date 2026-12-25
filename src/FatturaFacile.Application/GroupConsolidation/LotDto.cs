// <copyright file="LotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>An intragroup lot whose unrealized profit is eliminated; amounts are four decimal texts.</summary>
public record LotDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the kind.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets where the lot comes from.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the selling entity.</summary>
    public Guid SellerNodeId { get; init; }

    /// <summary>Gets the buying entity.</summary>
    public Guid BuyerNodeId { get; init; }

    /// <summary>Gets the name of the selling entity.</summary>
    public string SellerName { get; init; } = string.Empty;

    /// <summary>Gets the name of the buying entity.</summary>
    public string BuyerName { get; init; } = string.Empty;

    /// <summary>Gets the item.</summary>
    public string ItemReference { get; init; } = string.Empty;

    /// <summary>Gets the lot reference.</summary>
    public string? LotReference { get; init; }

    /// <summary>Gets the quantity sold.</summary>
    public string OriginalQuantity { get; init; } = string.Empty;

    /// <summary>Gets the quantity still in the group.</summary>
    public string RemainingQuantity { get; init; } = string.Empty;

    /// <summary>Gets the transfer price of one unit.</summary>
    public string UnitTransferPrice { get; init; } = string.Empty;

    /// <summary>Gets the value still in the books of the buyer.</summary>
    public string RemainingValue { get; init; } = string.Empty;

    /// <summary>Gets the carrying value of the seller.</summary>
    public string? SellerCarryingValue { get; init; }

    /// <summary>Gets the margin of the seller, in percent.</summary>
    public string SellerMarginPct { get; init; } = string.Empty;

    /// <summary>Gets the useful life, in years.</summary>
    public int? UsefulLifeYears { get; init; }

    /// <summary>Gets the years passed since the sale.</summary>
    public string? YearsElapsed { get; init; }

    /// <summary>Gets the tax rate of the buyer.</summary>
    public string BuyerTaxRatePct { get; init; } = string.Empty;

    /// <summary>Gets the unrealized profit, before the share of the parties.</summary>
    public string UpiAmount { get; init; } = string.Empty;

    /// <summary>Gets the deferred tax asset, before the share of the parties.</summary>
    public string DtaAmount { get; init; } = string.Empty;

    /// <summary>Gets the depreciation that is reversed, before the share of the parties.</summary>
    public string DepreciationAdjustment { get; init; } = string.Empty;
}
