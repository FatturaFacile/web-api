// <copyright file="AdjustmentLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Adjustments;

/// <summary>
/// One line of a stock adjustment request.
/// </summary>
/// <param name="StockItemId">The stock item (required, one of the tenant).</param>
/// <param name="WarehouseBinId">The bin (required, one of the tenant).</param>
/// <param name="QuantityDelta">The quantity to add (positive) or remove (negative); required, not zero.</param>
/// <param name="UnitCost">The unit cost; required, not negative.</param>
/// <param name="LotId">The lot, if any.</param>
public sealed record AdjustmentLineInput(
    Optional<Guid?> StockItemId,
    Optional<Guid?> WarehouseBinId,
    Optional<decimal?> QuantityDelta,
    Optional<decimal?> UnitCost,
    Optional<Guid?> LotId);
