// <copyright file="GetDossierSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="GetDossierSummaryQuery"/>: only the documents the caller may see are counted.</summary>
/// <param name="versions">The versions.</param>
/// <param name="access">The access rules.</param>
/// <param name="finder">The dossier finder.</param>
/// <param name="executor">The query executor.</param>
public sealed class GetDossierSummaryQueryHandler(IRepository<DmsDocumentVersion> versions, DmsAccess access, DmsDossierFinder finder, IQueryExecutor executor)
    : IRequestHandler<GetDossierSummaryQuery, DmsDossierSummaryDto>
{
    /// <inheritdoc/>
    public Task<DmsDossierSummaryDto> Handle(GetDossierSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsDossierSummaryDto> HandleCoreAsync(GetDossierSummaryQuery request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var label = await finder.RequireAsync(request.Type, request.Id, cancellationToken).ConfigureAwait(false);
        var documents = await finder.DocumentsAsync(viewer, request.Type, request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(documents.Select(d => new { d.DocumentType, d.IsConfidential, d.CreatedAt }), cancellationToken).ConfigureAwait(false);
        var sizes = await executor.ToListAsync(
            versions.Query().Where(v => v.BlobId != null && documents.Any(d => d.Id == v.DocumentId && d.CurrentVersion == v.VersionNumber)).Select(v => v.SizeBytes),
            cancellationToken).ConfigureAwait(false);
        return new DmsDossierSummaryDto(
            request.Type,
            request.Id,
            label,
            rows.Count,
            rows.Count(r => r.IsConfidential),
            sizes.Sum(),
            rows.Max(r => r.CreatedAt),
            [.. rows.GroupBy(r => r.DocumentType, StringComparer.Ordinal).OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => new DmsDossierTypeCountDto(g.Key, g.Count()))]);
    }
}
