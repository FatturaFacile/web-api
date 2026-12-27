// <copyright file="AttachRecordTagCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Collaboration;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Handles <see cref="AttachRecordTagCommand"/>.</summary>
/// <param name="records">The record types.</param>
/// <param name="catalog">The tags of the company.</param>
/// <param name="tags">The tags.</param>
/// <param name="links">The links.</param>
/// <param name="executor">The query executor.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AttachRecordTagCommandHandler(
    CollaborationRecords records,
    CollaborationTags catalog,
    IRepository<CollabTag> tags,
    IRepository<CollabTaggable> links,
    IQueryExecutor executor,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AttachRecordTagCommand, IReadOnlyList<CollabTagDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CollabTagDto>> Handle(AttachRecordTagCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CollabTagDto>> HandleCoreAsync(AttachRecordTagCommand request, CancellationToken cancellationToken)
    {
        var (source, record) = await records.RequireAsync(request.RecordType, request.RecordId, cancellationToken).ConfigureAwait(false);
        var type = source.Key;
        var recordId = record.Id;
        var tagId = request.Input.TagId is { } sent
            ? await OwnTagAsync(sent, cancellationToken).ConfigureAwait(false)
            : await TagByNameAsync(request.Input.Name!.Trim(), cancellationToken).ConfigureAwait(false);
        if (!await links.AnyAsync(l => l.TagId == tagId && l.TaggableType == type && l.TaggableId == recordId, cancellationToken).ConfigureAwait(false))
        {
            await links.AddAsync(new CollabTaggable { TagId = tagId, TaggableType = type, TaggableId = recordId }, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await catalog.OfRecordAsync(type, recordId, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid> OwnTagAsync(Guid id, CancellationToken cancellationToken) =>
        await tags.AnyAsync(t => t.Id == id, cancellationToken).ConfigureAwait(false) ? id : throw CollaborationErrors.UnknownTag();

    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    private IQueryable<CollabTag> Named(string lower) => tags.Query().Where(t => t.Name.ToLower() == lower).OrderBy(t => t.CreatedAt).Take(1);

    private async Task<Guid> TagByNameAsync(string name, CancellationToken cancellationToken)
    {
        var found = await executor.ToListAsync(Named(name.ToLowerInvariant()), cancellationToken).ConfigureAwait(false);
        if (found.Count > 0)
        {
            return found[0].Id;
        }

        // Saved with the link below: one transaction for the new tag and its first use.
        var tag = new CollabTag { Name = name };
        await tags.AddAsync(tag, cancellationToken).ConfigureAwait(false);
        return tag.Id;
    }
}
