// <copyright file="TransferStockCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Movements;

/// <summary>
/// Relocates stock between two bins of the same warehouse (the legacy "StockMovementController@transfer"): the source bin gives
/// up the quantity, the destination bin receives it and one "INTERNAL_TRANSFER" movement is recorded.
/// </summary>
public sealed record TransferStockCommand : ICommand<StockMovementDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the stock item (required).
    /// </summary>
    public Optional<Guid?> StockItemId { get; init; }

    /// <summary>
    /// Gets the warehouse both bins belong to (required).
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the quantity to move (required, at least 0.0001).
    /// </summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>
    /// Gets the detailed movement type; only "INTERNAL_TRANSFER" is accepted.
    /// </summary>
    public Optional<string?> MovementType { get; init; }

    /// <summary>
    /// Gets the bin the stock leaves (required).
    /// </summary>
    public Optional<Guid?> SourceBinId { get; init; }

    /// <summary>
    /// Gets the bin the stock enters (required, not the source bin).
    /// </summary>
    public Optional<Guid?> DestinationBinId { get; init; }

    /// <summary>
    /// Gets the lot to move; the first stock of the item in the source bin when it is not given.
    /// </summary>
    public Optional<Guid?> StockLotId { get; init; }

    /// <summary>
    /// Gets the serial number to move; it is only checked for restrictions, as serial moves are not recorded yet.
    /// </summary>
    public Optional<Guid?> StockSerialNumberId { get; init; }

    /// <summary>
    /// Gets the unit cost; the moving average cost, else the standard cost, of the item when it is not given.
    /// </summary>
    public Optional<decimal?> UnitCost { get; init; }

    /// <summary>
    /// Gets the type of the document that caused the transfer (at most 255 characters).
    /// </summary>
    public Optional<string?> ReferenceType { get; init; }

    /// <summary>
    /// Gets the identifier of the document that caused the transfer.
    /// </summary>
    public Optional<Guid?> ReferenceId { get; init; }

    /// <summary>
    /// Gets the notes (at most 1000 characters).
    /// </summary>
    public Optional<string?> Notes { get; init; }
}
