// <copyright file="InventoryPeriodClosingLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// The valuation of one stock item in a period closing (table "inventory_period_closing_lines"): the quantity on hand in the
/// warehouse at the unit cost of the valuation method of the item.
/// </summary>
/// <param name="inventoryPeriodClosingId">The closing.</param>
/// <param name="stockItemId">The stock item.</param>
/// <param name="valuationMethod">The valuation method.</param>
/// <param name="quantityOnHand">The quantity on hand.</param>
/// <param name="unitCost">The unit cost.</param>
/// <param name="totalValuation">The total valuation.</param>
public sealed class InventoryPeriodClosingLine(Guid inventoryPeriodClosingId, Guid stockItemId, string valuationMethod, decimal quantityOnHand, decimal unitCost, decimal totalValuation)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the closing.
    /// </summary>
    public Guid InventoryPeriodClosingId { get; } = inventoryPeriodClosingId;

    /// <summary>
    /// Gets the stock item.
    /// </summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>
    /// Gets the valuation method.
    /// </summary>
    public string ValuationMethod { get; } = valuationMethod;

    /// <summary>
    /// Gets the quantity on hand.
    /// </summary>
    public decimal QuantityOnHand { get; } = quantityOnHand;

    /// <summary>
    /// Gets the unit cost.
    /// </summary>
    public decimal UnitCost { get; } = unitCost;

    /// <summary>
    /// Gets the total valuation.
    /// </summary>
    public decimal TotalValuation { get; } = totalValuation;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
