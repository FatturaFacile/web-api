// <copyright file="StockValuationSnapshotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// A stored valuation snapshot.
/// </summary>
/// <param name="Id">The snapshot.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="StockItemId">The item.</param>
/// <param name="SnapshotDate">The day of the snapshot.</param>
/// <param name="ValuationMethod">The method that was used.</param>
/// <param name="QuantityOnHand">The quantity held by the warehouse.</param>
/// <param name="UnitCost">The unit cost of the method.</param>
/// <param name="TotalValuation">The total valuation.</param>
public sealed record StockValuationSnapshotDto(
    Guid Id,
    Guid WarehouseId,
    Guid StockItemId,
    DateOnly SnapshotDate,
    string ValuationMethod,
    decimal QuantityOnHand,
    decimal UnitCost,
    decimal TotalValuation);
