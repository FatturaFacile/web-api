// <copyright file="DetachRecordTagCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Collaboration;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Handles <see cref="DetachRecordTagCommand"/>.</summary>
/// <param name="records">The record types.</param>
/// <param name="catalog">The tags of the company.</param>
/// <param name="links">The links.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DetachRecordTagCommandHandler(CollaborationRecords records, CollaborationTags catalog, IRepository<CollabTaggable> links, IUnitOfWork unitOfWork)
    : IRequestHandler<DetachRecordTagCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DetachRecordTagCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DetachRecordTagCommand request, CancellationToken cancellationToken)
    {
        var (source, record) = await records.RequireAsync(request.RecordType, request.RecordId, cancellationToken).ConfigureAwait(false);
        var tag = await catalog.RequireAsync(request.TagId, cancellationToken).ConfigureAwait(false);
        var type = source.Key;
        var recordId = record.Id;
        var tagId = tag.Id;
        foreach (var link in await links.ListAsync(l => l.TagId == tagId && l.TaggableType == type && l.TaggableId == recordId, cancellationToken).ConfigureAwait(false))
        {
            links.Remove(link);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
