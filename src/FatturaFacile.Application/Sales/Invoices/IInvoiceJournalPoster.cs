// <copyright file="IInvoiceJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Books the ledger entry of a sales document that is being issued (see <see cref="InvoiceJournalPoster"/>). The consumers depend on this abstraction.
/// </summary>
public interface IInvoiceJournalPoster
{
    /// <summary>
    /// Creates the posting accounts the entry of a document needs. Creating an account saves the pending changes, so this runs
    /// before the lines of a new document are staged.
    /// </summary>
    /// <param name="invoice">The document.</param>
    /// <param name="items">The lines of the document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the accounts exist.</returns>
    public Task PrepareAsync(Invoice invoice, IReadOnlyList<InvoiceItem> items, CancellationToken cancellationToken);

    /// <summary>
    /// Books the ledger entry of an issued document; nothing is booked for a document that moves no amount.
    /// </summary>
    /// <param name="invoice">The document.</param>
    /// <param name="items">The lines of the document, which may not be saved yet.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry, or <see langword="null"/> when nothing was booked.</returns>
    public Task<Guid?> PostAsync(Invoice invoice, IReadOnlyList<InvoiceItem> items, CancellationToken cancellationToken);
}
