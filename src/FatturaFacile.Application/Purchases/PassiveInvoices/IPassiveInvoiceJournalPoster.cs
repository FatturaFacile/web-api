// <copyright file="IPassiveInvoiceJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// Books the ledger entries of a received supplier document (see <see cref="PassiveInvoiceJournalPoster"/>). The consumers depend on this abstraction.
/// </summary>
public interface IPassiveInvoiceJournalPoster
{
    /// <summary>
    /// Books the entry of a received document.
    /// </summary>
    /// <param name="invoice">The document.</param>
    /// <param name="lines">Its lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, or <see langword="null"/> when the document has nothing to book.</returns>
    public Task<Guid?> PostAsync(PassiveInvoice invoice, IReadOnlyList<PassiveInvoiceLine> lines, CancellationToken cancellationToken);

    /// <summary>
    /// Books the reclassification of amounts of a posted document from their cost account to another one.
    /// </summary>
    /// <param name="invoice">The posted document.</param>
    /// <param name="moves">The amounts that move and the cost account each had before the change.</param>
    /// <param name="newAccountId">The account the amounts moved to.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, or <see langword="null"/> when the document is not posted or nothing moved.</returns>
    public Task<Guid?> ReclassifyAsync(PassiveInvoice invoice, IReadOnlyList<(Guid? OldAccountId, decimal Amount)> moves, Guid newAccountId, CancellationToken cancellationToken);
}
