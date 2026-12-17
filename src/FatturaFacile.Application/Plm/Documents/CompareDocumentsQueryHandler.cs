// <copyright file="CompareDocumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Compares two revisions.</summary>
/// <param name="documents">The documents.</param>
/// <param name="versions">The versions.</param>
/// <param name="revisions">The revisions.</param>
public sealed class CompareDocumentsQueryHandler(IRepository<TechnicalDocument> documents, IRepository<TechnicalDocumentVersion> versions, IRepository<ItemRevision> revisions)
    : IRequestHandler<CompareDocumentsQuery, DocumentComparisonDto>
{
    /// <inheritdoc/>
    public Task<DocumentComparisonDto> Handle(CompareDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ComparedDocumentDto>> CurrentFilesAsync(Guid revisionId, CancellationToken cancellationToken)
    {
        var rows = await documents.ListAsync(d => d.RevisionId == revisionId && d.Status != PlmVocabulary.Obsolete, cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(d => d.Id).ToList();
        var files = (await versions.ListAsync(v => ids.Contains(v.DocumentId), cancellationToken).ConfigureAwait(false))
            .ToDictionary(v => (v.DocumentId, v.Version));
        return
        [
            .. rows.Where(d => files.ContainsKey((d.Id, d.CurrentVersion)))
                .OrderBy(d => d.Code, StringComparer.Ordinal)
                .Select(d => new ComparedDocumentDto(d.Code, d.Title, d.Category, d.Status, d.CurrentVersion, files[(d.Id, d.CurrentVersion)].FileName, files[(d.Id, d.CurrentVersion)].ChecksumSha256)),
        ];
    }

    private async Task<DocumentComparisonDto> HandleCoreAsync(CompareDocumentsQuery request, CancellationToken cancellationToken)
    {
        var from = Guid.Parse(request.FromRevisionId!);
        var to = Guid.Parse(request.ToRevisionId!);
        if (!await revisions.AnyAsync(r => r.Id == from, cancellationToken).ConfigureAwait(false)
            || !await revisions.AnyAsync(r => r.Id == to, cancellationToken).ConfigureAwait(false))
        {
            throw PlmErrors.RevisionNotFound();
        }

        var before = await CurrentFilesAsync(from, cancellationToken).ConfigureAwait(false);
        var after = await CurrentFilesAsync(to, cancellationToken).ConfigureAwait(false);
        return DocumentComparison.Compare(from, to, before, after);
    }
}
