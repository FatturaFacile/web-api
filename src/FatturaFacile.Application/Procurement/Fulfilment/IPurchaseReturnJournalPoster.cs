// <copyright file="IPurchaseReturnJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Books the entry of goods returned to a supplier (see <see cref="PurchaseReturnJournalPoster"/>). The consumers depend on this abstraction.
/// </summary>
public interface IPurchaseReturnJournalPoster
{
    /// <summary>
    /// Books the entry of a purchase return.
    /// </summary>
    /// <param name="purchaseReturn">The return.</param>
    /// <param name="lines">Its lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, or <see langword="null"/> when the goods have no value.</returns>
    public Task<Guid?> PostAsync(PurchaseReturn purchaseReturn, IReadOnlyList<PurchaseReturnLine> lines, CancellationToken cancellationToken);
}
