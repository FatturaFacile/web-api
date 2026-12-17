// <copyright file="DocumentReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Plm.Revisions;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Builds the responses of documents.</summary>
/// <param name="items">The items.</param>
/// <param name="revisions">The revisions.</param>
/// <param name="versions">The versions.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DocumentReader(
    IRepository<ManufacturingItem> items,
    IRepository<ItemRevision> revisions,
    IRepository<TechnicalDocumentVersion> versions,
    IMapper mapper)
{
    /// <summary>Describes one document with its versions.</summary>
    /// <param name="document">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    public Task<DocumentDto> DescribeAsync(TechnicalDocument document, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        return DescribeWithVersionsAsync(document, cancellationToken);
    }

    /// <summary>Describes documents without their versions.</summary>
    /// <param name="documents">The documents.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The responses in the same order.</returns>
    public Task<IReadOnlyList<DocumentDto>> DescribeAllAsync(IReadOnlyCollection<TechnicalDocument> documents, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(documents);
        return DescribeCoreAsync(documents, cancellationToken);
    }

    private async Task<DocumentDto> DescribeWithVersionsAsync(TechnicalDocument document, CancellationToken cancellationToken)
    {
        var described = await DescribeCoreAsync([document], cancellationToken).ConfigureAwait(false);
        var id = document.Id;
        var rows = await versions.ListAsync(v => v.DocumentId == id, cancellationToken).ConfigureAwait(false);
        return described[0] with { Versions = [.. rows.OrderByDescending(v => v.Version).Select(mapper.Map<DocumentVersionDto>)] };
    }

    private async Task<IReadOnlyList<DocumentDto>> DescribeCoreAsync(IReadOnlyCollection<TechnicalDocument> documents, CancellationToken cancellationToken)
    {
        var itemIds = documents.Select(d => d.ItemId).Distinct().ToList();
        var revisionIds = documents.Where(d => d.RevisionId is not null).Select(d => d.RevisionId!.Value).Distinct().ToList();
        var foundItems = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var foundRevisions = (await revisions.ListAsync(r => revisionIds.Contains(r.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id);
        return
        [
            .. documents.Select(d => mapper.Map<DocumentDto>(d) with
            {
                Item = foundItems.TryGetValue(d.ItemId, out var item)
                    ? new RevisionItemDto { Id = item.Id, ItemCode = item.ItemCode, Name = item.Name }
                    : null,
                Revision = d.RevisionId is { } revisionId && foundRevisions.TryGetValue(revisionId, out var revision)
                    ? new DocumentRevisionDto { Id = revision.Id, Revision = revision.Revision, Status = revision.Status }
                    : null,
            }),
        ];
    }
}
