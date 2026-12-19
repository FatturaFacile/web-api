// <copyright file="GetDocumentVersionFileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="GetDocumentVersionFileQuery"/>; every read is written to the audit ledger.</summary>
/// <param name="access">Who may do what.</param>
/// <param name="finder">The document finder.</param>
/// <param name="versionFinder">The version finder.</param>
/// <param name="reader">The vault reader.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetDocumentVersionFileQueryHandler(
    DmsAccess access,
    DmsDocumentFinder finder,
    DmsVersionFinder versionFinder,
    DmsFileReader reader,
    DmsAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetDocumentVersionFileQuery, DmsFileDto>
{
    /// <inheritdoc/>
    public Task<DmsFileDto> Handle(GetDocumentVersionFileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsFileDto> HandleCoreAsync(GetDocumentVersionFileQuery request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        var version = await versionFinder.RequireAsync(document.Id, request.VersionId, cancellationToken).ConfigureAwait(false);
        if (request.Inline && !DmsFileRules.IsPreviewable(version.MimeType))
        {
            throw DmsDocumentErrors.PreviewUnavailable();
        }

        var file = await reader.ReadAsync(version, cancellationToken).ConfigureAwait(false);
        await audit.AppendAsync(
            request.Inline ? DmsAudit.VersionPreviewed : DmsAudit.VersionDownloaded,
            document,
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["version"] = version.VersionNumber, ["sha256"] = version.Sha256 },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return file;
    }
}
