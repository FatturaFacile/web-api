// <copyright file="PickStop.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// One stop of a pick list before it is put in walking order.
/// </summary>
/// <param name="StockItemId">The stock item.</param>
/// <param name="WarehouseBinId">The bin to pick from.</param>
/// <param name="LotId">The lot, if any.</param>
/// <param name="Quantity">The quantity to pick.</param>
public sealed record PickStop(Guid StockItemId, Guid WarehouseBinId, Guid? LotId, decimal Quantity);
