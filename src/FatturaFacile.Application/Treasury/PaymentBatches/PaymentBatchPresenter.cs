// <copyright file="PaymentBatchPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Turns a payment batch into its representation.
/// </summary>
public static class PaymentBatchPresenter
{
    /// <summary>Presents a batch.</summary>
    /// <param name="batch">The batch.</param>
    /// <param name="lines">The payments of the batch, or <see langword="null"/> to leave them out (a list).</param>
    /// <returns>The batch, as the API shows it.</returns>
    public static PaymentBatchDto Present(PaymentBatch batch, IEnumerable<PaymentLine>? lines)
    {
        ArgumentNullException.ThrowIfNull(batch);
        return new PaymentBatchDto(
            batch.Id,
            batch.BankAccountId,
            batch.BatchReference,
            batch.PaymentMethod,
            batch.Format,
            batch.PainVersion,
            batch.ExecutionDate,
            batch.TotalAmount,
            batch.Currency,
            batch.ItemCount,
            batch.Status,
            batch.ExportedAt,
            batch.CreatedAt,
            batch.UpdatedAt,
            lines?.OrderBy(l => l.LineNumber).Select(Present).ToList());
    }

    private static PaymentLineDto Present(PaymentLine line) =>
        new(
            line.Id,
            line.PaymentBatchId,
            line.LineNumber,
            line.RecipientType,
            line.RecipientName,
            line.RecipientIban,
            line.RecipientBic,
            line.Amount,
            line.Currency,
            line.RemittanceReference,
            line.Status,
            line.ErrorCode,
            line.ErrorMessage,
            line.ExecutionDate);
}
