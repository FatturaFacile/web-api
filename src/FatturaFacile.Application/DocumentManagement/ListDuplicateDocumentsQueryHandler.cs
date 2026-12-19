// <copyright file="ListDuplicateDocumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="ListDuplicateDocumentsQuery"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="versions">The versions.</param>
/// <param name="executor">The query executor.</param>
public sealed class ListDuplicateDocumentsQueryHandler(DmsAccess access, IRepository<DmsDocumentVersion> versions, IQueryExecutor executor)
    : IRequestHandler<ListDuplicateDocumentsQuery, IReadOnlyList<DmsDuplicateGroupDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DmsDuplicateGroupDto>> Handle(ListDuplicateDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<DmsDuplicateGroupDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var visible = await access.VisibleDocumentsAsync(viewer, cancellationToken).ConfigureAwait(false);
        var current = visible
            .Where(d => d.CurrentVersion > 0)
            .Join(
                versions.Query(),
                d => new { d.Id, d.CurrentVersion },
                v => new { Id = v.DocumentId, CurrentVersion = v.VersionNumber },
                (d, v) => new { d.Id, d.Title, d.FolderId, d.CreatedAt, v.Sha256, v.SizeBytes });
        var rows = await executor.ToListAsync(current, cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows
                .GroupBy(r => r.Sha256, StringComparer.Ordinal)
                .Where(g => g.Skip(1).Any())
                .Select(g => new DmsDuplicateGroupDto(
                    g.Key,
                    g.First().SizeBytes,
                    g.Count(),
                    [.. g.OrderBy(r => r.CreatedAt).ThenBy(r => r.Id).Select(r => new DmsDuplicateDocumentDto(r.Id, r.Title, r.FolderId, r.CreatedAt))]))
                .OrderByDescending(g => g.Count)
                .ThenBy(g => g.Sha256, StringComparer.Ordinal),
        ];
    }
}
