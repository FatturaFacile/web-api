// <copyright file="MarkRibaReceiptPaidCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Registers the collection of a presented Ri.Ba. receipt through the ordinary invoice payment flow. The amount is posted to the ledger
/// account of the bank of the batch and added to its balance.
/// </summary>
public sealed record MarkRibaReceiptPaidCommand : ICommand<RibaReceiptDto>, ITransactionalRequest
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MarkRibaReceiptPaidCommand"/> class.
    /// </summary>
    /// <param name="receiptId">The receipt.</param>
    public MarkRibaReceiptPaidCommand(Guid receiptId)
    {
        ReceiptId = receiptId;
    }

    /// <summary>Gets the receipt.</summary>
    public Guid ReceiptId { get; }

    /// <summary>Gets the day the money was collected.</summary>
    public Optional<DateOnly?> PaidAt { get; init; }
}
