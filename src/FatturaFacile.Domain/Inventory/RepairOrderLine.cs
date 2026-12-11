// <copyright file="RepairOrderLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A spare part used on a repair (table "repair_order_lines"), taken from stock.
/// </summary>
/// <param name="repairOrderId">The repair.</param>
/// <param name="stockItemId">The spare part.</param>
/// <param name="lotId">The lot the part came from, if any.</param>
/// <param name="quantity">The quantity used.</param>
/// <param name="unitCost">The unit cost of the movement that took the part out.</param>
/// <param name="lineTotal">The cost of the line.</param>
/// <param name="stockMovementId">The stock movement of the part.</param>
public sealed class RepairOrderLine(Guid repairOrderId, Guid stockItemId, Guid? lotId, decimal quantity, decimal unitCost, decimal lineTotal, Guid? stockMovementId)
    : BaseEnterpriseEntity, ITenantEntity
{
    private RepairOrderLine()
        : this(Guid.Empty, Guid.Empty, lotId: null, 0m, 0m, 0m, stockMovementId: null)
    {
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the repair.
    /// </summary>
    public Guid RepairOrderId { get; } = repairOrderId;

    /// <summary>
    /// Gets the spare part.
    /// </summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>
    /// Gets the lot the part came from, if any.
    /// </summary>
    public Guid? LotId { get; } = lotId;

    /// <summary>
    /// Gets the quantity used.
    /// </summary>
    public decimal Quantity { get; } = quantity;

    /// <summary>
    /// Gets the unit cost.
    /// </summary>
    public decimal UnitCost { get; } = unitCost;

    /// <summary>
    /// Gets the cost of the line.
    /// </summary>
    public decimal LineTotal { get; } = lineTotal;

    /// <summary>
    /// Gets the stock movement that took the part out of stock.
    /// </summary>
    public Guid? StockMovementId { get; } = stockMovementId;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
