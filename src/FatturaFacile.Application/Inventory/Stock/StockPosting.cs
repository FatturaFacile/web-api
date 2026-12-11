// <copyright file="StockPosting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Stock;

/// <summary>
/// One stock correction to post to the stock ledger.
/// </summary>
/// <param name="Item">The stock item.</param>
/// <param name="BinId">The bin.</param>
/// <param name="BinBarcode">The barcode of the bin, for the error messages.</param>
/// <param name="WarehouseId">The warehouse of the bin.</param>
/// <param name="QuantityDelta">The quantity to add (positive) or remove (negative); never zero.</param>
/// <param name="UnitCost">The unit cost given by the caller; zero falls back to the moving average and the standard cost.</param>
/// <param name="LotId">The lot, if any.</param>
/// <param name="OriginType">The type of the document that causes the movement.</param>
/// <param name="OriginId">The document that causes the movement.</param>
/// <param name="Notes">The notes of the movement.</param>
/// <param name="MovementType">The detailed movement type; <see langword="null"/> records an adjustment.</param>
public sealed record StockPosting(StockItem Item, Guid BinId, string BinBarcode, Guid WarehouseId, decimal QuantityDelta, decimal UnitCost, Guid? LotId, string OriginType, Guid OriginId, string? Notes, string? MovementType = null);
