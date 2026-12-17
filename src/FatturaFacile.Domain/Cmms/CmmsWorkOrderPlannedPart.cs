// <copyright file="CmmsWorkOrderPlannedPart.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Cmms;

/// <summary>A spare part planned on a work order, before it is consumed.</summary>
public sealed class CmmsWorkOrderPlannedPart : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the work order.</summary>
    public Guid WorkOrderId { get; set; }

    /// <summary>Gets or sets the catalogue product.</summary>
    public Guid ProductId { get; set; }

    /// <summary>Gets or sets the planned quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the unit cost when planned.</summary>
    public decimal UnitCost { get; set; }

    /// <summary>Gets or sets the warehouse to take it from.</summary>
    public Guid? WarehouseId { get; set; }

    /// <summary>Gets or sets the consumed quantity.</summary>
    public decimal QuantityConsumed { get; set; }

    /// <summary>Gets or sets when it was last consumed.</summary>
    public DateTime? ConsumedAt { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
