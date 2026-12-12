// <copyright file="InventoryCostLayer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// One persistent cost layer of a stock item (table "inventory_cost_layers"): the quantity that came in with one receipt, adjustment or
/// opening balance, what is left of it and what a unit of it costs. Issues consume the layers first in, first out; landed costs raise the
/// unit cost of a layer.
/// </summary>
/// <param name="stockItemId">The stock item.</param>
/// <param name="sourceType">What created the layer ("receipt", "adjustment" or "opening_balance").</param>
/// <param name="receivedAt">When the stock came in (UTC).</param>
/// <param name="layerSequence">The tie-breaker of the first-in, first-out order within the same moment.</param>
/// <param name="originalQuantity">The quantity that came in.</param>
/// <param name="unitCost">The cost of a unit on arrival.</param>
public sealed class InventoryCostLayer(Guid stockItemId, string sourceType, DateTime receivedAt, long layerSequence, decimal originalQuantity, decimal unitCost)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The source of a layer made by a goods receipt.
    /// </summary>
    public const string ReceiptSource = "receipt";

    /// <summary>
    /// The source of a layer made by a stock adjustment.
    /// </summary>
    public const string AdjustmentSource = "adjustment";

    /// <summary>
    /// The source of a layer that covers stock that had no layer.
    /// </summary>
    public const string OpeningBalanceSource = "opening_balance";

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the company of the layer, if any.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the stock item.
    /// </summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>
    /// Gets the warehouse the stock came into, if known.
    /// </summary>
    public Guid? WarehouseId { get; private set; }

    /// <summary>
    /// Gets the lot, if the stock is tracked by lot.
    /// </summary>
    public Guid? LotId { get; private set; }

    /// <summary>
    /// Gets the stock movement that made the layer, if any.
    /// </summary>
    public Guid? SourceMovementId { get; private set; }

    /// <summary>
    /// Gets what made the layer.
    /// </summary>
    public string SourceType { get; } = sourceType;

    /// <summary>
    /// Gets the purchase receipt behind the layer, if any.
    /// </summary>
    public Guid? ReceiptId { get; private set; }

    /// <summary>
    /// Gets when the stock came in (UTC).
    /// </summary>
    public DateTime ReceivedAt { get; } = receivedAt;

    /// <summary>
    /// Gets the tie-breaker of the first-in, first-out order within the same moment.
    /// </summary>
    public long LayerSequence { get; } = layerSequence;

    /// <summary>
    /// Gets the quantity that came in.
    /// </summary>
    public decimal OriginalQuantity { get; } = originalQuantity;

    /// <summary>
    /// Gets the quantity not consumed yet.
    /// </summary>
    public decimal RemainingQuantity { get; private set; } = originalQuantity;

    /// <summary>
    /// Gets the cost of a unit on arrival.
    /// </summary>
    public decimal UnitCost { get; } = unitCost;

    /// <summary>
    /// Gets the landed cost added to a unit.
    /// </summary>
    public decimal LandedCostUnit { get; private set; }

    /// <summary>
    /// Gets the currency of the costs.
    /// </summary>
    public string Currency { get; private set; } = "EUR";

    /// <summary>
    /// Gets the unit cost with the landed cost.
    /// </summary>
    public decimal EffectiveUnitCost => UnitCost + LandedCostUnit;

    /// <summary>
    /// Gets the quantity consumed so far.
    /// </summary>
    public decimal ConsumedQuantity => OriginalQuantity - RemainingQuantity;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Scopes the layer to a company.
    /// </summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Sets where the layer comes from.
    /// </summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="lotId">The lot.</param>
    /// <param name="sourceMovementId">The stock movement that made the layer.</param>
    /// <param name="receiptId">The purchase receipt.</param>
    /// <param name="currency">The currency of the costs.</param>
    public void Origin(Guid? warehouseId, Guid? lotId, Guid? sourceMovementId, Guid? receiptId, string currency)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        WarehouseId = warehouseId;
        LotId = lotId;
        SourceMovementId = sourceMovementId;
        ReceiptId = receiptId;
        Currency = currency;
    }

    /// <summary>
    /// Consumes a quantity of the layer.
    /// </summary>
    /// <param name="quantity">The quantity, not more than what is left.</param>
    public void Consume(decimal quantity)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(quantity, RemainingQuantity);
        RemainingQuantity -= quantity;
    }

    /// <summary>
    /// Adds (or, when negative, takes back) a landed cost per unit.
    /// </summary>
    /// <param name="delta">The change of the landed cost of a unit.</param>
    public void Uplift(decimal delta) => LandedCostUnit = Math.Max(0m, LandedCostUnit + delta);
}
