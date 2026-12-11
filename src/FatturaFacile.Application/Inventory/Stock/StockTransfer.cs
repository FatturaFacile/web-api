// <copyright file="StockTransfer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Stock;

/// <summary>
/// A relocation of stock between two bins of one warehouse, as <see cref="StockTransferExecutor"/> executes it.
/// </summary>
/// <param name="Item">The item.</param>
/// <param name="Source">The bin the stock leaves.</param>
/// <param name="Destination">The bin the stock enters.</param>
/// <param name="WarehouseId">The warehouse of both bins.</param>
/// <param name="Quantity">The quantity, already rounded.</param>
/// <param name="LotId">The lot to move, or <see langword="null"/> for the stock of the bin without lot preference.</param>
/// <param name="UnitCost">The unit cost given, or 0 to use the cost of the item.</param>
/// <param name="MovementType">The detailed movement type to record.</param>
/// <param name="ReferenceType">The type of the document the movement refers to.</param>
/// <param name="ReferenceId">The document the movement refers to.</param>
/// <param name="Notes">The notes.</param>
public sealed record StockTransfer(
    StockItem Item,
    WarehouseBin Source,
    WarehouseBin Destination,
    Guid WarehouseId,
    decimal Quantity,
    Guid? LotId,
    decimal UnitCost,
    string MovementType,
    string? ReferenceType,
    Guid? ReferenceId,
    string? Notes);
