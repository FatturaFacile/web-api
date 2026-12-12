// <copyright file="CreateTransferOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Creates a draft transfer order between two warehouses (the legacy "TransferOrderController::store"). No stock moves until the order
/// is approved and shipped.
/// </summary>
public sealed record CreateTransferOrderCommand : ICommand<TransferOrderDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the warehouse the stock leaves (required).
    /// </summary>
    public Optional<Guid?> SourceWarehouseId { get; init; }

    /// <summary>
    /// Gets the warehouse the stock goes to (required, not the source).
    /// </summary>
    public Optional<Guid?> DestinationWarehouseId { get; init; }

    /// <summary>
    /// Gets the day the stock is wanted at the destination.
    /// </summary>
    public Optional<DateOnly?> RequestedDate { get; init; }

    /// <summary>
    /// Gets the notes (at most 2000 characters).
    /// </summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>
    /// Gets the lines (required, 1 to 500).
    /// </summary>
    public Optional<IReadOnlyList<TransferOrderLineInput>?> Lines { get; init; }
}
