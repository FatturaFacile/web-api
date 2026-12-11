// <copyright file="StockBalanceAsOfDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Quants;

/// <summary>
/// What a bin held of an item (and lot) at a past moment.
/// </summary>
/// <param name="WarehouseBinId">The bin.</param>
/// <param name="StockItemId">The item.</param>
/// <param name="LotId">The lot, if the stock is lot tracked.</param>
/// <param name="Quantity">The quantity the bin held.</param>
public sealed record StockBalanceAsOfDto(Guid WarehouseBinId, Guid StockItemId, Guid? LotId, decimal Quantity);
