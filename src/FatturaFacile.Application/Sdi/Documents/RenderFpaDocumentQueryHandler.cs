// <copyright file="RenderFpaDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Application.Sdi.Xml;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// Handles <see cref="RenderFpaDocumentQuery"/>. An envelope without a stored file is not found.
/// </summary>
/// <param name="documents">The envelopes.</param>
/// <param name="files">The file store.</param>
public sealed class RenderFpaDocumentQueryHandler(IRepository<FpaDocument> documents, ISdiFileStore files)
    : IRequestHandler<RenderFpaDocumentQuery, string>
{
    /// <inheritdoc />
    public Task<string> Handle(RenderFpaDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<string> HandleCoreAsync(RenderFpaDocumentQuery request, CancellationToken cancellationToken)
    {
        var document = await documents.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(FpaDocument), request.Id);
        var xml = document.XmlStoragePath is { } path
            ? await files.ReadAsync(path, cancellationToken).ConfigureAwait(false)
            : null;
        return xml is null
            ? throw EntityNotFoundException.For("FpaDocumentFile", request.Id)
            : FatturaPaStylesheetRenderer.Render(xml, request.Style);
    }
}
