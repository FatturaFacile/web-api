// <copyright file="InventoryCostLayerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// A cost layer: one receipt of an item into a warehouse with what is left of it after the outflows (the legacy "InventoryCostLayerResource").
/// </summary>
/// <param name="Id">The receipt movement the layer comes from.</param>
/// <param name="ItemId">The item.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="LotId">The lot, if the receipt was lot tracked.</param>
/// <param name="LayerSequence">The position of the layer among the receipts of the item in the warehouse (1 is the oldest).</param>
/// <param name="SourceType">What produced the receipt (its origin document type, reference type or movement type).</param>
/// <param name="ReceivedAt">When the goods came in (UTC).</param>
/// <param name="OriginalQuantity">The quantity received.</param>
/// <param name="RemainingQuantity">The quantity still held by the layer.</param>
/// <param name="UnitCost">The unit cost of the receipt.</param>
/// <param name="LandedCostUnit">The landed cost added per unit by the applied landed cost documents.</param>
/// <param name="EffectiveUnitCost">The unit cost plus the landed cost per unit.</param>
/// <param name="ReceiptId">The document the goods were received on, if any.</param>
public sealed record InventoryCostLayerDto(
    Guid Id,
    Guid ItemId,
    Guid WarehouseId,
    Guid? LotId,
    int LayerSequence,
    string SourceType,
    DateTime ReceivedAt,
    decimal OriginalQuantity,
    decimal RemainingQuantity,
    decimal UnitCost,
    decimal LandedCostUnit,
    decimal EffectiveUnitCost,
    Guid? ReceiptId);
