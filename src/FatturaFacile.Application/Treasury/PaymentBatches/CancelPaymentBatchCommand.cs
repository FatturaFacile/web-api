// <copyright file="CancelPaymentBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Cancels a payment batch, recording the reason on its payments.
/// </summary>
public sealed record CancelPaymentBatchCommand : ICommand<PaymentBatchDto>, ITransactionalRequest
{
    /// <summary>The reason recorded when none is given.</summary>
    public const string DefaultReason = "Cancelled by Treasury operator";

    /// <summary>
    /// Initializes a new instance of the <see cref="CancelPaymentBatchCommand"/> class.
    /// </summary>
    /// <param name="batchId">The batch.</param>
    public CancelPaymentBatchCommand(Guid batchId)
    {
        BatchId = batchId;
    }

    /// <summary>Gets the batch.</summary>
    public Guid BatchId { get; }

    /// <summary>Gets why the batch is cancelled.</summary>
    public Optional<string?> Reason { get; init; }
}
