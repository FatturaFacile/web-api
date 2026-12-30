// <copyright file="InventoryProfitLot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.GroupConsolidation;

/// <summary>An intercompany stock or fixed asset lot with unrealized profit.</summary>
public sealed class InventoryProfitLot : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the perimeter.</summary>
    public Guid PerimeterId { get; set; }

    /// <summary>Gets or sets inventory or fixed_asset.</summary>
    public string Kind { get; set; } = "inventory";

    /// <summary>Gets or sets the origin.</summary>
    public string Source { get; set; } = "manual";

    /// <summary>Gets or sets the seller.</summary>
    public Guid SellerNodeId { get; set; }

    /// <summary>Gets or sets the buyer.</summary>
    public Guid BuyerNodeId { get; set; }

    /// <summary>Gets or sets the item.</summary>
    public string ItemReference { get; set; } = string.Empty;

    /// <summary>Gets or sets the lot.</summary>
    public string? LotReference { get; set; }

    /// <summary>Gets or sets the original quantity.</summary>
    public decimal OriginalQuantity { get; set; }

    /// <summary>Gets or sets the quantity still held.</summary>
    public decimal RemainingQuantity { get; set; }

    /// <summary>Gets or sets the unit transfer price.</summary>
    public decimal UnitTransferPrice { get; set; }

    /// <summary>Gets or sets the value still held.</summary>
    public decimal RemainingValue { get; set; }

    /// <summary>Gets or sets the carrying value of the seller.</summary>
    public decimal? SellerCarryingValue { get; set; }

    /// <summary>Gets or sets the margin of the seller.</summary>
    public decimal SellerMarginPct { get; set; }

    /// <summary>Gets or sets the useful life.</summary>
    public int? UsefulLifeYears { get; set; }

    /// <summary>Gets or sets the years elapsed.</summary>
    public decimal? YearsElapsed { get; set; }

    /// <summary>Gets or sets the tax rate of the buyer.</summary>
    public decimal BuyerTaxRatePct { get; set; }

    /// <summary>Gets or sets the unrealized profit.</summary>
    public decimal UpiAmount { get; set; }

    /// <summary>Gets or sets the deferred tax asset.</summary>
    public decimal DtaAmount { get; set; }

    /// <summary>Gets or sets the depreciation adjustment.</summary>
    public decimal DepreciationAdjustment { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
