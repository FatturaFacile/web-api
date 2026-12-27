// <copyright file="CollaborationTags.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Collaboration;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Collaboration;

/// <summary>The shared tags of the active company. The tenant filter of the context keeps every read inside it.</summary>
/// <param name="tags">The tags.</param>
/// <param name="links">The links.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CollaborationTags(IRepository<CollabTag> tags, IRepository<CollabTaggable> links, IQueryExecutor executor, IMapper mapper)
{
    /// <summary>Gets a tag of the company, tracked.</summary>
    /// <param name="id">The tag.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked row.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The company has no such tag.</exception>
    public async Task<CollabTag> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var tag = await tags.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return tag is { IsDeleted: false } ? tag : throw CollaborationErrors.TagNotFound();
    }

    /// <summary>Refuses a name that another tag of the company has.</summary>
    /// <param name="name">The name.</param>
    /// <param name="except">The tag being renamed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The name is taken.</exception>
    public async Task RequireFreeNameAsync(string name, Guid? except, CancellationToken cancellationToken)
    {
        if (await tags.AnyAsync(t => t.Name == name && t.Id != except, cancellationToken).ConfigureAwait(false))
        {
            throw CollaborationErrors.DuplicateTagName();
        }
    }

    /// <summary>Lists the tags of a record, by name.</summary>
    /// <param name="type">The record type key.</param>
    /// <param name="recordId">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tags.</returns>
    public async Task<IReadOnlyList<CollabTagDto>> OfRecordAsync(string type, Guid recordId, CancellationToken cancellationToken)
    {
        var tagIds = links.Query().Where(l => l.TaggableType == type && l.TaggableId == recordId).Select(l => l.TagId);
        var rows = await executor.ToListAsync(tags.Query().Where(t => tagIds.Contains(t.Id)).OrderBy(t => t.Name).ThenBy(t => t.Id), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(mapper.Map<CollabTagDto>)];
    }
}
