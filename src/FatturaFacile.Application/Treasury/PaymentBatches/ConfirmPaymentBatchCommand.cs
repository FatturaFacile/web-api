// <copyright file="ConfirmPaymentBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Records the manual confirmation of the bank outcome: every payment still pending is executed.
/// </summary>
public sealed record ConfirmPaymentBatchCommand : ICommand<PaymentBatchDto>, ITransactionalRequest
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConfirmPaymentBatchCommand"/> class.
    /// </summary>
    /// <param name="batchId">The batch.</param>
    public ConfirmPaymentBatchCommand(Guid batchId)
    {
        BatchId = batchId;
    }

    /// <summary>Gets the batch.</summary>
    public Guid BatchId { get; }

    /// <summary>Gets the reference the bank gave to the transmission.</summary>
    public Optional<string?> BankReference { get; init; }

    /// <summary>Gets the value date of the payments, today when left out.</summary>
    public Optional<DateOnly?> ValueDate { get; init; }
}
