// <copyright file="ImportPain002Command.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Applies the pain.002 status report of the bank to a payment batch.
/// </summary>
public sealed record ImportPain002Command : ICommand<PaymentBatchDto>, ITransactionalRequest
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImportPain002Command"/> class.
    /// </summary>
    /// <param name="batchId">The batch.</param>
    public ImportPain002Command(Guid batchId)
    {
        BatchId = batchId;
    }

    /// <summary>Gets the batch.</summary>
    public Guid BatchId { get; }

    /// <summary>Gets the text of the status report.</summary>
    public Optional<string?> Xml { get; init; }
}
