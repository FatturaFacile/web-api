// <copyright file="ManufacturingSubcontractLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A component sent to a subcontractor.</summary>
public sealed class ManufacturingSubcontractLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the subcontract order.</summary>
    public Guid SubcontractOrderId { get; set; }

    /// <summary>Gets or sets the component line of the production order.</summary>
    public Guid ProductionOrderLineId { get; set; }

    /// <summary>Gets or sets the component item.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the quantity sent.</summary>
    public decimal QuantitySent { get; set; }

    /// <summary>Gets or sets the quantity consumed.</summary>
    public decimal QuantityConsumed { get; set; }

    /// <summary>Gets or sets the quantity returned.</summary>
    public decimal QuantityReturned { get; set; }

    /// <summary>Gets the quantity still at the subcontractor.</summary>
    public decimal QuantityHeld => Math.Max(0m, QuantitySent - QuantityConsumed - QuantityReturned);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
