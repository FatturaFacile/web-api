// <copyright file="ListTagRecordsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Collaboration;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Handles <see cref="ListTagRecordsQuery"/>.</summary>
/// <param name="catalog">The tags of the company.</param>
/// <param name="links">The links.</param>
/// <param name="records">The record types.</param>
/// <param name="executor">The query executor.</param>
/// <param name="translator">The translator.</param>
public sealed class ListTagRecordsQueryHandler(CollaborationTags catalog, IRepository<CollabTaggable> links, CollaborationRecords records, IQueryExecutor executor, ITranslator translator)
    : IRequestHandler<ListTagRecordsQuery, IReadOnlyList<CollaborationSearchHitDto>>
{
    private const int MaxLinks = 200;

    /// <inheritdoc/>
    public Task<IReadOnlyList<CollaborationSearchHitDto>> Handle(ListTagRecordsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CollaborationSearchHitDto>> HandleCoreAsync(ListTagRecordsQuery request, CancellationToken cancellationToken)
    {
        var tag = await catalog.RequireAsync(request.TagId, cancellationToken).ConfigureAwait(false);
        var tagId = tag.Id;
        var readable = await records.ReadableAsync(cancellationToken).ConfigureAwait(false);
        List<string> keys = [.. readable.Select(s => s.Key)];
        if (CollaborationText.NullIfBlank(request.Type) is { } type)
        {
            keys = [.. keys.Where(k => string.Equals(k, type, StringComparison.Ordinal))];
        }

        var rows = await executor.ToListAsync(
            links.Query().Where(l => l.TagId == tagId && keys.Contains(l.TaggableType)).OrderBy(l => l.CreatedAt).ThenBy(l => l.Id).Take(MaxLinks),
            cancellationToken).ConfigureAwait(false);

        List<CollaborationSearchHitDto> hits = [];
        foreach (var group in rows.GroupBy(l => l.TaggableType, StringComparer.Ordinal))
        {
            var source = readable.First(s => string.Equals(s.Key, group.Key, StringComparison.Ordinal));
            var found = await source.FindManyAsync([.. group.Select(l => l.TaggableId)], records.TenantId(), cancellationToken).ConfigureAwait(false);
            var byId = found.ToDictionary(r => r.Id);
            var label = await translator.LabelOfAsync(source, cancellationToken).ConfigureAwait(false);
            foreach (var link in group)
            {
                if (byId.TryGetValue(link.TaggableId, out var record))
                {
                    hits.Add(new CollaborationSearchHitDto(source.Key, label, record.Id, record.Title, record.Subtitle, record.Path));
                }
            }
        }

        return hits;
    }
}
