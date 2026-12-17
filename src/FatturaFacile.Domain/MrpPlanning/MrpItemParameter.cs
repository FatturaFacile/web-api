// <copyright file="MrpItemParameter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MrpPlanning;

/// <summary>The planning parameters of an item that the manufacturing item does not carry.</summary>
public sealed class MrpItemParameter : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the manufacturing item.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the lot sizing rule.</summary>
    public string LotSizingRule { get; set; } = MrpVocabulary.LotForLot;

    /// <summary>Gets or sets the economic order quantity.</summary>
    public decimal EoqQuantity { get; set; }

    /// <summary>Gets or sets the days covered by one order.</summary>
    public int FixedDaysOfSupply { get; set; }

    /// <summary>Gets or sets the scrap of the produced or bought item.</summary>
    public decimal ScrapPercentage { get; set; }

    /// <summary>Gets or sets the preferred supplier.</summary>
    public Guid? SupplierId { get; set; }

    /// <summary>Gets or sets the ISO country of the supplier.</summary>
    public string? SupplierCountry { get; set; }

    /// <summary>Gets or sets the customs clearance days.</summary>
    public int? CustomsClearanceDays { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
