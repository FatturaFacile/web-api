// <copyright file="InventoryAdjustmentLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// One correction of a stock adjustment (table "inventory_adjustment_lines"): a signed quantity of a stock item in a bin. The
/// legacy backend kept these lines in the context snapshot of the approval workflow; here they are stored with the adjustment
/// so that an approval posts exactly the lines that were submitted.
/// </summary>
/// <param name="inventoryAdjustmentId">The adjustment.</param>
/// <param name="stockItemId">The stock item.</param>
/// <param name="warehouseBinId">The bin.</param>
/// <param name="quantityDelta">The quantity to add (positive) or remove (negative); never zero.</param>
/// <param name="unitCost">The unit cost (not negative).</param>
/// <param name="lotId">The lot, if any.</param>
public sealed class InventoryAdjustmentLine(Guid inventoryAdjustmentId, Guid stockItemId, Guid warehouseBinId, decimal quantityDelta, decimal unitCost, Guid? lotId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the adjustment.
    /// </summary>
    public Guid InventoryAdjustmentId { get; } = inventoryAdjustmentId;

    /// <summary>
    /// Gets the stock item.
    /// </summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>
    /// Gets the bin.
    /// </summary>
    public Guid WarehouseBinId { get; } = warehouseBinId;

    /// <summary>
    /// Gets the quantity delta.
    /// </summary>
    public decimal QuantityDelta { get; } = quantityDelta;

    /// <summary>
    /// Gets the unit cost.
    /// </summary>
    public decimal UnitCost { get; } = unitCost;

    /// <summary>
    /// Gets the lot, if any.
    /// </summary>
    public Guid? LotId { get; } = lotId;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
