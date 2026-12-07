// <copyright file="IPurchaseReturnJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Books the ledger entry of the credit note of a purchase return (see <see cref="PurchaseReturnJournalPoster"/>). The consumers depend on this abstraction.
/// </summary>
public interface IPurchaseReturnJournalPoster
{
    /// <summary>
    /// Books the entry of the credit note of a return.
    /// </summary>
    /// <param name="purchaseReturn">The return.</param>
    /// <param name="document">The supplier credit note that was linked, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, or <see langword="null"/> when the return has no value to credit.</returns>
    public Task<Guid?> PostAsync(PurchaseReturn purchaseReturn, PassiveInvoice? document, CancellationToken cancellationToken);
}
