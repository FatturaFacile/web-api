// <copyright file="StockBalance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Stock;

/// <summary>
/// The quantity of one item (and lot) in one bin at a moment.
/// </summary>
/// <param name="BinId">The bin.</param>
/// <param name="StockItemId">The item.</param>
/// <param name="LotId">The lot, if any.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record StockBalance(Guid BinId, Guid StockItemId, Guid? LotId, decimal Quantity);
