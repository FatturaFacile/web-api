// <copyright file="WorkOrderPart.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>A spare part issued from the inventory to a work order.</summary>
public sealed class WorkOrderPart : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the work order.</summary>
    public Guid WorkOrderId { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid ProductId { get; set; }

    /// <summary>Gets or sets the warehouse the part left, if any.</summary>
    public Guid? WarehouseId { get; set; }

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the unit cost.</summary>
    public decimal UnitCost { get; set; }

    /// <summary>Gets or sets the total cost.</summary>
    public decimal TotalCost { get; set; }

    /// <summary>Gets or sets the stock movement, if the product is stock tracked.</summary>
    public Guid? StockMovementId { get; set; }

    /// <summary>Gets or sets the user who issued the part.</summary>
    public Guid? ConsumedByUserId { get; set; }

    /// <summary>Gets or sets when the part was issued.</summary>
    public DateTime ConsumedAt { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
