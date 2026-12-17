// <copyright file="ProductionOrderLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A component requirement of a production order.</summary>
public sealed class ProductionOrderLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Consumed automatically by confirmations and receipts.</summary>
    public const string Backflush = "backflush";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the order.</summary>
    public Guid ProductionOrderId { get; set; }

    /// <summary>Gets or sets the component item.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the BOM line it comes from.</summary>
    public Guid? BomComponentId { get; set; }

    /// <summary>Gets or sets the operation sequence that consumes it.</summary>
    public int? OperationSequence { get; set; }

    /// <summary>Gets or sets the issue method.</summary>
    public string IssueMethod { get; set; } = string.Empty;

    /// <summary>Gets or sets the quantity per produced unit.</summary>
    public decimal QuantityPerUnit { get; set; }

    /// <summary>Gets or sets the required quantity.</summary>
    public decimal RequiredQuantity { get; set; }

    /// <summary>Gets or sets the reserved quantity.</summary>
    public decimal AllocatedQuantity { get; set; }

    /// <summary>Gets or sets the issued quantity.</summary>
    public decimal ConsumedQuantity { get; set; }

    /// <summary>Gets or sets the unit of measure.</summary>
    public string Uom { get; set; } = "PCS";

    /// <summary>Gets or sets the standard unit cost.</summary>
    public decimal UnitCost { get; set; }

    /// <summary>Gets or sets the standard cost of the requirement.</summary>
    public decimal TotalCost { get; set; }

    /// <summary>Gets or sets the actual cost issued.</summary>
    public decimal IssuedCost { get; set; }

    /// <summary>Gets or sets the stock reservation.</summary>
    public Guid? ReservationId { get; set; }

    /// <summary>Gets or sets the warehouse.</summary>
    public Guid? WarehouseId { get; set; }

    /// <summary>Gets the quantity still to issue.</summary>
    public decimal OpenQuantity => Math.Max(0m, RequiredQuantity - ConsumedQuantity);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
