// <copyright file="DownloadSddMandateDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Handles <see cref="DownloadSddMandateDocumentQuery"/>.</summary>
/// <param name="store">The mandate store.</param>
/// <param name="files">The file store.</param>
public sealed class DownloadSddMandateDocumentQueryHandler(SddMandateStore store, ITreasuryFileStore files)
    : IRequestHandler<DownloadSddMandateDocumentQuery, SddMandateDocumentDto>
{
    /// <inheritdoc/>
    public Task<SddMandateDocumentDto> Handle(DownloadSddMandateDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SddMandateDocumentDto> HandleCoreAsync(DownloadSddMandateDocumentQuery request, CancellationToken cancellationToken)
    {
        var mandate = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var content = mandate.DocumentPath is { } path ? await files.ReadAsync(path, cancellationToken).ConfigureAwait(false) : null;
        return content is null
            ? throw SddMandateErrors.NoDocument()
            : new SddMandateDocumentDto(mandate.DocumentName ?? "mandate", content);
    }
}
