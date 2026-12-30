// <copyright file="SearchCollaborationRecordsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Handles <see cref="SearchCollaborationRecordsQuery"/>.</summary>
/// <param name="records">The record types.</param>
/// <param name="translator">The translator.</param>
public sealed class SearchCollaborationRecordsQueryHandler(CollaborationRecords records, ITranslator translator)
    : IRequestHandler<SearchCollaborationRecordsQuery, IReadOnlyList<CollaborationSearchHitDto>>
{
    private const int DefaultLimit = 5;

    /// <inheritdoc/>
    public Task<IReadOnlyList<CollaborationSearchHitDto>> Handle(SearchCollaborationRecordsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CollaborationSearchHitDto>> HandleCoreAsync(SearchCollaborationRecordsQuery request, CancellationToken cancellationToken)
    {
        var term = request.Term!.ToLowerInvariant();
        var limit = request.Limit ?? DefaultLimit;
        List<CollaborationSearchHitDto> hits = [];
        foreach (var source in await records.ReadableAsync(cancellationToken).ConfigureAwait(false))
        {
            if (request.Types is { Count: > 0 } types && !types.Contains(source.Key, StringComparer.Ordinal))
            {
                continue;
            }

            var found = await source.SearchAsync(term, records.TenantId(), limit, cancellationToken).ConfigureAwait(false);
            if (found.Count == 0)
            {
                continue;
            }

            var label = await translator.LabelOfAsync(source, cancellationToken).ConfigureAwait(false);
            hits.AddRange(found.Select(r => new CollaborationSearchHitDto(source.Key, label, r.Id, r.Title, r.Subtitle, r.Path)));
        }

        return hits;
    }
}
