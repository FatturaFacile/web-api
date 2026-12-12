// <copyright file="InventoryLandedCostAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// The share of a landed cost document that one receipt layer took (table "inventory_landed_cost_allocations"): what went to the
/// stock on hand, to the goods already sold and to the purchase price variance.
/// </summary>
/// <param name="documentId">The landed cost document.</param>
/// <param name="purchaseReceiptId">The purchase receipt.</param>
/// <param name="stockItemId">The item.</param>
/// <param name="lotId">The lot, if the receipt was lot tracked.</param>
/// <param name="costLayerId">The cost layer (the receipt movement).</param>
/// <param name="valuationMethod">The valuation method of the item.</param>
public sealed class InventoryLandedCostAllocation(Guid documentId, Guid purchaseReceiptId, Guid stockItemId, Guid? lotId, Guid costLayerId, string valuationMethod)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the landed cost document.</summary>
    public Guid DocumentId { get; } = documentId;

    /// <summary>Gets the purchase receipt.</summary>
    public Guid PurchaseReceiptId { get; } = purchaseReceiptId;

    /// <summary>Gets the item.</summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>Gets the lot.</summary>
    public Guid? LotId { get; } = lotId;

    /// <summary>Gets the cost layer (the receipt movement).</summary>
    public Guid CostLayerId { get; } = costLayerId;

    /// <summary>Gets the valuation method of the item.</summary>
    public string ValuationMethod { get; } = valuationMethod;

    /// <summary>Gets the basis of the share.</summary>
    public decimal BasisValue { get; private set; }

    /// <summary>Gets the share.</summary>
    public decimal AllocatedAmount { get; private set; }

    /// <summary>Gets the part that stays on the stock on hand.</summary>
    public decimal ToInventoryAmount { get; private set; }

    /// <summary>Gets the part that belongs to goods already sold.</summary>
    public decimal ToCogsAmount { get; private set; }

    /// <summary>Gets the part that goes to the purchase price variance.</summary>
    public decimal ToVarianceAmount { get; private set; }

    /// <summary>Gets the unit cost the layer gained.</summary>
    public decimal LayerUnitUplift { get; private set; }

    /// <summary>Gets the unit cost the weighted average gained.</summary>
    public decimal AverageCostUplift { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the amounts of the share.
    /// </summary>
    /// <param name="basisValue">The basis the share was computed on.</param>
    /// <param name="amounts">The share and its three destinations: the share, the part on hand, the part sold and the variance.</param>
    /// <param name="layerUnitUplift">The unit cost the layer gained.</param>
    /// <param name="averageCostUplift">The unit cost the weighted average gained.</param>
    public void SetAmounts(decimal basisValue, (decimal Allocated, decimal ToInventory, decimal ToCogs, decimal ToVariance) amounts, decimal layerUnitUplift, decimal averageCostUplift)
    {
        BasisValue = basisValue;
        AllocatedAmount = amounts.Allocated;
        ToInventoryAmount = amounts.ToInventory;
        ToCogsAmount = amounts.ToCogs;
        ToVarianceAmount = amounts.ToVariance;
        LayerUnitUplift = layerUnitUplift;
        AverageCostUplift = averageCostUplift;
    }
}
