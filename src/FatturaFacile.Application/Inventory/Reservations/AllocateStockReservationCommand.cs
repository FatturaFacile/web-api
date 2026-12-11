// <copyright file="AllocateStockReservationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Reservations;

/// <summary>
/// Reserves stock of an item in a warehouse for a document (the legacy "StockReservationController::store").
/// </summary>
public sealed record AllocateStockReservationCommand : ICommand<StockReservationDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the item (required).
    /// </summary>
    public Optional<Guid?> StockItemId { get; init; }

    /// <summary>
    /// Gets the warehouse (required).
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the quantity (required, at least 0.0001).
    /// </summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>
    /// Gets the table of the document the stock is held for (required, at most 100 characters).
    /// </summary>
    public Optional<string?> SourceType { get; init; }

    /// <summary>
    /// Gets the document the stock is held for (required).
    /// </summary>
    public Optional<Guid?> SourceId { get; init; }

    /// <summary>
    /// Gets the bin to take the stock from.
    /// </summary>
    public Optional<Guid?> WarehouseBinId { get; init; }

    /// <summary>
    /// Gets the lot to take.
    /// </summary>
    public Optional<Guid?> LotId { get; init; }

    /// <summary>
    /// Gets the moment the reservation lapses (after now).
    /// </summary>
    public Optional<DateTime?> ExpiresAt { get; init; }
}
