// <copyright file="SlottingStockRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// The stock of an item in a bin, as the slotting analysis reads it.
/// </summary>
/// <param name="StockItemId">The stock item.</param>
/// <param name="BinId">The bin.</param>
/// <param name="Quantity">The quantity on hand.</param>
public sealed record SlottingStockRow(Guid StockItemId, Guid BinId, decimal Quantity);
