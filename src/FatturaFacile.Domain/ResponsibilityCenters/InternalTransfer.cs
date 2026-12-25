// <copyright file="InternalTransfer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ResponsibilityCenters;

/// <summary>Goods or services one responsibility center hands to another (table "rc_internal_transfers"); management accounting only.</summary>
public sealed class InternalTransfer : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplying center.</summary>
    public Guid FromCenterId { get; set; }

    /// <summary>Gets or sets the receiving center.</summary>
    public Guid ToCenterId { get; set; }

    /// <summary>Gets or sets the date.</summary>
    public DateOnly TransferDate { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the standard cost per unit.</summary>
    public decimal UnitCost { get; set; }

    /// <summary>Gets or sets the pricing rule applied.</summary>
    public string PricingRule { get; set; } = ResponsibilityCenterVocabulary.StandardCost;

    /// <summary>Gets or sets the mark-up applied, in percent.</summary>
    public decimal MarkupPct { get; set; }

    /// <summary>Gets or sets the quantity at standard cost.</summary>
    public decimal StandardCostAmount { get; set; }

    /// <summary>Gets or sets the amount charged to the receiving center.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the currency of the supplying center.</summary>
    public string Currency { get; set; } = "CHF";

    /// <summary>Gets or sets the external reference.</summary>
    public string? Reference { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
