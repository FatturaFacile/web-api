// <copyright file="PreviewSdiHtmlQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Xml;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// Handles <see cref="PreviewSdiHtmlQuery"/>.
/// </summary>
/// <param name="loader">Reads the invoice.</param>
/// <param name="metadataStore">The SDI state of the invoices.</param>
public sealed class PreviewSdiHtmlQueryHandler(FatturaPaSourceLoader loader, IRepository<SdiInvoiceMetadata> metadataStore)
    : IRequestHandler<PreviewSdiHtmlQuery, string>
{
    /// <inheritdoc />
    public Task<string> Handle(PreviewSdiHtmlQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<string> HandleCoreAsync(PreviewSdiHtmlQuery request, CancellationToken cancellationToken)
    {
        var source = await loader.LoadAsync(request.InvoiceId, cancellationToken).ConfigureAwait(false);
        var stored = (await metadataStore.ListAsync(m => m.InvoiceId == request.InvoiceId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var xml = string.IsNullOrEmpty(stored?.XmlContent) ? FatturaPaWriter.Build(source) : stored.XmlContent;
        return FatturaPaHtmlRenderer.Render(xml);
    }
}
