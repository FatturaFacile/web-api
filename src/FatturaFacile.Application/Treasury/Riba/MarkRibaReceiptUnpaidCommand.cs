// <copyright file="MarkRibaReceiptUnpaidCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Records an insoluto. A collection already registered is undone, the invoice is open again and the balance of the bank account of the
/// batch gives the amount back. The commission of the bank is stored on the receipt and posted to the ledger: debit of the account the
/// banking preference "riba_unpaid_fee_account_code" names (the bank charges account when unset), credit of the bank of the batch, whose
/// balance it reduces.
/// </summary>
public sealed record MarkRibaReceiptUnpaidCommand : ICommand<RibaReceiptDto>, ITransactionalRequest
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MarkRibaReceiptUnpaidCommand"/> class.
    /// </summary>
    /// <param name="receiptId">The receipt.</param>
    public MarkRibaReceiptUnpaidCommand(Guid receiptId)
    {
        ReceiptId = receiptId;
    }

    /// <summary>Gets the receipt.</summary>
    public Guid ReceiptId { get; }

    /// <summary>Gets why the receipt was not paid.</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets the day of the insoluto.</summary>
    public Optional<DateOnly?> UnpaidAt { get; init; }

    /// <summary>Gets the commission the bank charged, if any.</summary>
    public Optional<decimal?> Fee { get; init; }
}
