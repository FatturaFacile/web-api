// <copyright file="StockLotBinInfo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// What a lot shows about one of its bins.
/// </summary>
/// <param name="Barcode">The barcode of the bin.</param>
/// <param name="Code">The code of the bin.</param>
/// <param name="WarehouseId">The warehouse of the bin.</param>
/// <param name="WarehouseName">The name of the warehouse.</param>
public sealed record StockLotBinInfo(string Barcode, string Code, Guid? WarehouseId, string? WarehouseName);
