// <copyright file="HealthExpenseDocumentReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HealthExpenses;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Reads the invoice or commercial document of the tenant that is being flagged.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="documents">The commercial documents.</param>
public sealed class HealthExpenseDocumentReader(IRepository<Invoice> invoices, IRepository<CommercialDocument> documents)
{
    /// <summary>Gets the facts of the document.</summary>
    /// <param name="documentType">One of <see cref="HealthExpenseDocumentTypes"/>.</param>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The facts.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The document does not exist in the tenant.</exception>
    public async Task<HealthExpenseDocument> RequireAsync(string documentType, Guid id, CancellationToken cancellationToken)
    {
        if (string.Equals(documentType, HealthExpenseDocumentTypes.Invoice, StringComparison.Ordinal))
        {
            var invoice = await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw HealthExpenseErrors.DocumentNotFound();
            return new HealthExpenseDocument(invoice.InvoiceNumber, invoice.Date, invoice.TotalGross);
        }

        var document = await documents.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw HealthExpenseErrors.DocumentNotFound();
        return new HealthExpenseDocument(document.DocumentNumber, document.IssueDate, document.TotalGross);
    }
}
