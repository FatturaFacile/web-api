// <copyright file="DmsInvoiceLinkTarget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Links a document to an invoice.</summary>
/// <param name="invoices">The invoices.</param>
public sealed class DmsInvoiceLinkTarget(IRepository<Invoice> invoices) : IDmsLinkTarget
{
    /// <inheritdoc/>
    public string Type => "invoice";

    /// <inheritdoc/>
    public async Task<string?> FindLabelAsync(Guid id, CancellationToken cancellationToken) =>
        (await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false))?.InvoiceNumber;
}
