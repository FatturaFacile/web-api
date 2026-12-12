// <copyright file="ExportPaymentBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Generates and freezes the pain.001 file of an approved payment batch. The file must still be sent to the bank, and the outcome
/// confirmed.
/// </summary>
public sealed record ExportPaymentBatchCommand : ICommand<PaymentBatchExportDto>, ITransactionalRequest
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExportPaymentBatchCommand"/> class.
    /// </summary>
    /// <param name="batchId">The batch.</param>
    public ExportPaymentBatchCommand(Guid batchId)
    {
        BatchId = batchId;
    }

    /// <summary>Gets the batch.</summary>
    public Guid BatchId { get; }

    /// <summary>Gets the protocol the file is sent with, "sepa_pain001" when left out.</summary>
    public Optional<string?> Protocol { get; init; }
}
