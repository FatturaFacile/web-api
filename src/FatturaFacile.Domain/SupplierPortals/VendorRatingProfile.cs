// <copyright file="VendorRatingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>The weights, tier thresholds and rolling window a company rates its suppliers with.</summary>
public sealed class VendorRatingProfile : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the weight of delivery punctuality.</summary>
    public decimal WeightDelivery { get; set; }

    /// <summary>Gets or sets the weight of incoming goods quality.</summary>
    public decimal WeightQuality { get; set; }

    /// <summary>Gets or sets the weight of price competitiveness.</summary>
    public decimal WeightPrice { get; set; }

    /// <summary>Gets or sets the weight of document compliance.</summary>
    public decimal WeightCompliance { get; set; }

    /// <summary>Gets or sets the lowest score of tier A.</summary>
    public decimal ThresholdA { get; set; }

    /// <summary>Gets or sets the lowest score of tier B.</summary>
    public decimal ThresholdB { get; set; }

    /// <summary>Gets or sets the lowest score of tier C.</summary>
    public decimal ThresholdC { get; set; }

    /// <summary>Gets or sets the rolling window in months.</summary>
    public int WindowMonths { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
