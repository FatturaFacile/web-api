// <copyright file="ListRecordTagsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Handles <see cref="ListRecordTagsQuery"/>.</summary>
/// <param name="records">The record types.</param>
/// <param name="catalog">The tags of the company.</param>
public sealed class ListRecordTagsQueryHandler(CollaborationRecords records, CollaborationTags catalog)
    : IRequestHandler<ListRecordTagsQuery, IReadOnlyList<CollabTagDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CollabTagDto>> Handle(ListRecordTagsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CollabTagDto>> HandleCoreAsync(ListRecordTagsQuery request, CancellationToken cancellationToken)
    {
        var (source, record) = await records.RequireAsync(request.RecordType, request.RecordId, cancellationToken).ConfigureAwait(false);
        return await catalog.OfRecordAsync(source.Key, record.Id, cancellationToken).ConfigureAwait(false);
    }
}
