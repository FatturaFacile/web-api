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
    /// Books the entry of a document that is being issued.
    /// </summary>
    /// <param name="invoice">The document, with its totals, exchange rate and due date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, or <see langword="null"/> when the document books nothing.</returns>
    public Task<Guid?> PostAsync(Invoice invoice, CancellationToken cancellationToken);
}
