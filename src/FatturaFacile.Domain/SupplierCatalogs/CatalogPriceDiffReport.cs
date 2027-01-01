// <copyright file="CatalogPriceDiffReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierCatalogs;

/// <summary>Price changes found by one import.</summary>
public sealed class CatalogPriceDiffReport : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the import id.</summary>
    public Guid ImportId { get; set; }

    /// <summary>Gets or sets the supplier id.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the threshold percent.</summary>
    public decimal ThresholdPercent { get; set; }

    /// <summary>Gets or sets the items compared.</summary>
    public int ItemsCompared { get; set; }

    /// <summary>Gets or sets the items changed.</summary>
    public int ItemsChanged { get; set; }

    /// <summary>Gets or sets the items above threshold.</summary>
    public int ItemsAboveThreshold { get; set; }

    /// <summary>Gets or sets the items new.</summary>
    public int ItemsNew { get; set; }

    /// <summary>Gets or sets the promoted impacted.</summary>
    public int PromotedImpacted { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = "ready";

    /// <summary>Gets or sets the generated at.</summary>
    public DateTime? GeneratedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
