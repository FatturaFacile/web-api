// <copyright file="CatalogPriceDiffItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierCatalogs;

/// <summary>The old and new price of one article.</summary>
public sealed class CatalogPriceDiffItem : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the report id.</summary>
    public Guid ReportId { get; set; }

    /// <summary>Gets or sets the external item id.</summary>
    public Guid ExternalItemId { get; set; }

    /// <summary>Gets or sets the supplier id.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the supplier sku.</summary>
    public string SupplierSku { get; set; } = string.Empty;

    /// <summary>Gets or sets the manufacturer code.</summary>
    public string? ManufacturerCode { get; set; }

    /// <summary>Gets or sets the ean gtin.</summary>
    public string? EanGtin { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the old list price.</summary>
    public decimal OldListPrice { get; set; }

    /// <summary>Gets or sets the new list price.</summary>
    public decimal NewListPrice { get; set; }

    /// <summary>Gets or sets the old net price.</summary>
    public decimal OldNetPrice { get; set; }

    /// <summary>Gets or sets the new net price.</summary>
    public decimal NewNetPrice { get; set; }

    /// <summary>Gets or sets the delta percent.</summary>
    public decimal DeltaPercent { get; set; }

    /// <summary>Gets or sets a value indicating whether exceeds threshold.</summary>
    public bool ExceedsThreshold { get; set; }

    /// <summary>Gets or sets a value indicating whether is promoted product.</summary>
    public bool IsPromotedProduct { get; set; }

    /// <summary>Gets or sets the promoted product id.</summary>
    public Guid? PromotedProductId { get; set; }

    /// <summary>Gets or sets the product cost price.</summary>
    public decimal? ProductCostPrice { get; set; }

    /// <summary>Gets or sets the product sale price.</summary>
    public decimal? ProductSalePrice { get; set; }

    /// <summary>Gets or sets the impacted quotes count.</summary>
    public int ImpactedQuotesCount { get; set; }

    /// <summary>Gets or sets the impacted boms count.</summary>
    public int ImpactedBomsCount { get; set; }

    /// <summary>Gets or sets the recalculated at.</summary>
    public DateTime? RecalculatedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
