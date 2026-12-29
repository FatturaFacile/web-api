// <copyright file="DownloadChildcareDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="DownloadChildcareDocumentQuery"/>.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="documents">The documents.</param>
/// <param name="files">The files.</param>
public sealed class DownloadChildcareDocumentQueryHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareChildDocument> documents,
    ChildcareDocumentFiles files)
    : IRequestHandler<DownloadChildcareDocumentQuery, ChildcareFileDto>
{
    /// <inheritdoc/>
    public Task<ChildcareFileDto> Handle(DownloadChildcareDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareFileDto> HandleCoreAsync(DownloadChildcareDocumentQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        var document = await documents.GetByIdAsync(request.DocumentId, cancellationToken).ConfigureAwait(false);
        if (document?.FilePath is not { } path
            || await files.ReadAsync(path, cancellationToken).ConfigureAwait(false) is not { } content)
        {
            throw ChildcareErrors.NotFound();
        }

        var title = string.Concat(document.Title.Select(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-' ? c : '_'));
        return new ChildcareFileDto(content, document.MimeType ?? "application/octet-stream", title + Path.GetExtension(path));
    }
}
