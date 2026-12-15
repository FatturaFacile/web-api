// <copyright file="DownloadRemittanceFileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Application.Treasury.Common;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Handles <see cref="DownloadRemittanceFileQuery"/>.</summary>
/// <param name="presenter">The presenter.</param>
/// <param name="store">The private file store.</param>
public sealed class DownloadRemittanceFileQueryHandler(RemittancePresenter presenter, ITreasuryFileStore store)
    : IRequestHandler<DownloadRemittanceFileQuery, RemittanceFileDto>
{
    /// <inheritdoc/>
    public Task<RemittanceFileDto> Handle(DownloadRemittanceFileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RemittanceFileDto> HandleCoreAsync(DownloadRemittanceFileQuery request, CancellationToken cancellationToken)
    {
        var batch = await presenter.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var path = (request.Kind ?? "main") switch
        {
            "main" => batch.GeneratedFilePath,
            "assifact" => batch.AssifactXmlFilePath,
            "fatturapa_cession" => batch.FatturapaCessionXmlPath,
            "cession_bordereau" => batch.CessionBordereauPath,
            _ => null,
        } ?? throw CollectionErrors.FileNotFound();
        var content = await store.ReadAsync(path, cancellationToken).ConfigureAwait(false) ?? throw CollectionErrors.FileNotFound();
        var name = Path.GetFileName(path);
        return new RemittanceFileDto(name, name.EndsWith(".xml", StringComparison.Ordinal) ? "application/xml" : "text/plain", content);
    }
}
