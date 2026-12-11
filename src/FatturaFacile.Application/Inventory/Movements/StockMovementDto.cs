// <copyright file="StockMovementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Movements;

/// <summary>
/// A stock movement with its item and bins.
/// </summary>
/// <param name="Id">The movement.</param>
/// <param name="MovementNumber">The movement number (the first eight characters of its identifier).</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="StockItemId">The stock item.</param>
/// <param name="SourceBinId">The bin the stock left.</param>
/// <param name="DestinationBinId">The bin the stock entered.</param>
/// <param name="MovementType">The movement type ("ADJUSTMENT_IN", ...).</param>
/// <param name="Quantity">The quantity moved.</param>
/// <param name="SignedQuantity">The quantity, negative when the stock left the warehouse.</param>
/// <param name="UnitCost">The unit cost.</param>
/// <param name="TotalValuation">The value of the movement.</param>
/// <param name="StockLotId">The lot.</param>
/// <param name="StockSerialNumberId">The serial number (always empty: serial moves are not ported yet).</param>
/// <param name="ReferenceType">The type of the document that caused the movement.</param>
/// <param name="ReferenceId">The document that caused the movement.</param>
/// <param name="CreatedBy">The user that executed the movement.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Item">The stock item, in short.</param>
/// <param name="SourceBin">The source bin, in short.</param>
/// <param name="DestinationBin">The destination bin, in short.</param>
/// <param name="CreatedAt">When the movement was recorded.</param>
public sealed record StockMovementDto(
    Guid Id,
    string MovementNumber,
    Guid? WarehouseId,
    Guid? StockItemId,
    Guid? SourceBinId,
    Guid? DestinationBinId,
    string? MovementType,
    decimal Quantity,
    decimal SignedQuantity,
    decimal UnitCost,
    decimal TotalValuation,
    Guid? StockLotId,
    Guid? StockSerialNumberId,
    string? ReferenceType,
    Guid? ReferenceId,
    Guid? CreatedBy,
    string? Notes,
    StockMovementItemDto? Item,
    StockMovementBinDto? SourceBin,
    StockMovementBinDto? DestinationBin,
    DateTime? CreatedAt);
