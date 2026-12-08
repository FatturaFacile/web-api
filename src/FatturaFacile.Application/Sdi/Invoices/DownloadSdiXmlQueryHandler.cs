// <copyright file="DownloadSdiXmlQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// Handles <see cref="DownloadSdiXmlQuery"/>: not found when the invoice or its file does not exist.
/// </summary>
/// <param name="invoices">The sales invoices.</param>
/// <param name="metadataStore">The SDI state of the invoices.</param>
public sealed class DownloadSdiXmlQueryHandler(IRepository<Invoice> invoices, IRepository<SdiInvoiceMetadata> metadataStore)
    : IRequestHandler<DownloadSdiXmlQuery, SdiXmlFile>
{
    private const string DefaultName = "invoice.xml";

    /// <inheritdoc />
    public Task<SdiXmlFile> Handle(DownloadSdiXmlQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SdiXmlFile> HandleCoreAsync(DownloadSdiXmlQuery request, CancellationToken cancellationToken)
    {
        _ = await invoices.GetByIdAsync(request.InvoiceId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), request.InvoiceId);
        var stored = (await metadataStore.ListAsync(m => m.InvoiceId == request.InvoiceId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return string.IsNullOrEmpty(stored?.XmlContent)
            ? throw EntityNotFoundException.For("SdiXmlFile", request.InvoiceId)
            : new SdiXmlFile(stored.FileName ?? DefaultName, stored.XmlContent);
    }
}
