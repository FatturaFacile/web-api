// <copyright file="RibaPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.PaymentBatches;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Turns the Ri.Ba. records into what the API shows.
/// </summary>
public static class RibaPresenter
{
    /// <summary>
    /// Presents a receipt.
    /// </summary>
    /// <param name="receipt">The receipt.</param>
    /// <returns>The receipt as the API shows it.</returns>
    public static RibaReceiptDto Present(RibaReceipt receipt)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        return new RibaReceiptDto(
            receipt.Id,
            receipt.RibaPresentationId,
            receipt.PaymentBatchId,
            receipt.PaymentLineId,
            receipt.InvoiceId,
            receipt.PaymentId,
            receipt.ReceiptNumber,
            receipt.DueDate,
            receipt.Amount,
            receipt.DebtorName,
            receipt.DebtorTaxCode,
            receipt.DebtorAddress,
            receipt.DebtorPostalCode,
            receipt.DebtorCity,
            receipt.DebtorAbi,
            receipt.DebtorCab,
            receipt.Status,
            receipt.UnpaidAt,
            receipt.UnpaidReason,
            receipt.UnpaidFee,
            receipt.CreatedAt,
            receipt.UpdatedAt);
    }

    /// <summary>
    /// Presents a presentation with its receipts.
    /// </summary>
    /// <param name="presentation">The presentation.</param>
    /// <param name="receipts">The receipts, in any order.</param>
    /// <param name="batch">The payment batch, or <see langword="null"/> when the answer leaves it out.</param>
    /// <returns>The presentation as the API shows it.</returns>
    public static RibaPresentationDto Present(RibaPresentation presentation, IEnumerable<RibaReceipt> receipts, PaymentBatch? batch)
    {
        ArgumentNullException.ThrowIfNull(presentation);
        ArgumentNullException.ThrowIfNull(receipts);
        return new RibaPresentationDto(
            presentation.Id,
            presentation.PaymentBatchId,
            presentation.SiaCode,
            presentation.FileName,
            presentation.FileSha256,
            presentation.ExportedAt,
            presentation.CreatedAt,
            presentation.UpdatedAt,
            [.. receipts.OrderBy(r => r.ReceiptNumber).Select(Present)],
            batch is null ? null : PaymentBatchPresenter.Present(batch, lines: null));
    }
}
