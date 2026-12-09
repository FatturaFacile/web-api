// <copyright file="IGoodsReceiptJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Books the accrual entry of a goods receipt (see <see cref="GoodsReceiptJournalPoster"/>). The consumers depend on this abstraction.
/// </summary>
public interface IGoodsReceiptJournalPoster
{
    /// <summary>
    /// Books the accrual of the accepted goods of a receipt.
    /// </summary>
    /// <param name="receipt">The receipt.</param>
    /// <param name="lines">Its lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, or <see langword="null"/> when the accepted goods have no value.</returns>
    public Task<Guid?> PostAsync(PurchaseReceipt receipt, IReadOnlyList<PurchaseReceiptLine> lines, CancellationToken cancellationToken);
}
