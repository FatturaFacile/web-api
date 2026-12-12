// <copyright file="ReceiveTransferOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Registers a receipt of a transfer order in transit (the legacy "TransferOrderController::receive"). The good units go from the
/// transit bin to the destination warehouse, the damaged ones stay on the transit bin. Without lines everything still in transit is
/// received.
/// </summary>
/// <param name="Id">The order.</param>
public sealed record ReceiveTransferOrderCommand(Guid Id) : ICommand<TransferOrderDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the lines received (1 to 500); everything in transit is received when missing or empty.
    /// </summary>
    public Optional<IReadOnlyList<TransferReceiptLineInput>?> Lines { get; init; }

    /// <summary>
    /// Gets a value indicating whether this is the last receipt: whatever did not arrive is then a shortage and the order moves to
    /// "received" or "discrepancy_pending" instead of "partially_received".
    /// </summary>
    public Optional<bool?> Final { get; init; }
}
