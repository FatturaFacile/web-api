// <copyright file="SupplierRatingSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierMaster;

/// <summary>One calculation of the vendor rating ("supplier_rating_snapshots").</summary>
public sealed class SupplierRatingSnapshot : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets when it was calculated.</summary>
    public DateTime CalculatedAt { get; set; }

    /// <summary>Gets or sets what asked for the calculation.</summary>
    public string Trigger { get; set; } = "manual";

    /// <summary>Gets or sets the score.</summary>
    public decimal Score { get; set; }

    /// <summary>Gets or sets the tier.</summary>
    public string Tier { get; set; } = "B";

    /// <summary>Gets or sets the on-time-in-full component.</summary>
    public decimal? OtifScore { get; set; }

    /// <summary>Gets or sets the quality component.</summary>
    public decimal? QualityScore { get; set; }

    /// <summary>Gets or sets the price component.</summary>
    public decimal? PriceScore { get; set; }

    /// <summary>Gets or sets the compliance component.</summary>
    public decimal? ComplianceScore { get; set; }

    /// <summary>Gets or sets the weights as JSON.</summary>
    public string? Weights { get; set; }

    /// <summary>Gets or sets the sample sizes as JSON.</summary>
    public string? Sample { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
