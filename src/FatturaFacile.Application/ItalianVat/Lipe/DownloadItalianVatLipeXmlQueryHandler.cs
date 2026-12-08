// <copyright file="DownloadItalianVatLipeXmlQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Returns the stored file, byte for byte the content that is signed.
/// </summary>
/// <param name="store">The store.</param>
public sealed class DownloadItalianVatLipeXmlQueryHandler(ItalianVatLipeStore store) : IRequestHandler<DownloadItalianVatLipeXmlQuery, ItalianVatExportFile>
{
    /// <inheritdoc />
    public Task<ItalianVatExportFile> Handle(DownloadItalianVatLipeXmlQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatExportFile> HandleCoreAsync(DownloadItalianVatLipeXmlQuery query, CancellationToken cancellationToken)
    {
        var communication = await store.FindAsync(query.Id, cancellationToken).ConfigureAwait(false);
        return new ItalianVatExportFile(communication.FileName ?? "lipe.xml", "application/xml", Encoding.UTF8.GetBytes(communication.XmlContent ?? string.Empty));
    }
}
