// <copyright file="DmsTagLinker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Checks the tags a request names and puts them on a document.</summary>
/// <param name="tags">The tags.</param>
/// <param name="documentTags">The tags put on documents.</param>
public sealed class DmsTagLinker(IRepository<DmsTag> tags, IRepository<DmsDocumentTag> documentTags)
{
    /// <summary>Requires every tag to exist in the company.</summary>
    /// <param name="tagIds">The tags; none is fine.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The distinct tags, in the order they were named.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A tag does not exist.</exception>
    public Task<IReadOnlyList<Guid>> RequireAsync(IReadOnlyList<Guid>? tagIds, CancellationToken cancellationToken) =>
        tagIds is { Count: > 0 } ? RequireCoreAsync(tagIds, cancellationToken) : Task.FromResult<IReadOnlyList<Guid>>([]);

    /// <summary>Puts tags on a document; the caller saves.</summary>
    /// <param name="documentId">The document.</param>
    /// <param name="tagIds">The checked tags.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AttachAsync(Guid documentId, IReadOnlyList<Guid> tagIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tagIds);
        return AttachCoreAsync(documentId, tagIds, cancellationToken);
    }

    private async Task<IReadOnlyList<Guid>> RequireCoreAsync(IReadOnlyList<Guid> tagIds, CancellationToken cancellationToken)
    {
        var known = (await tags.ListAsync(t => tagIds.Contains(t.Id), cancellationToken).ConfigureAwait(false)).Select(t => t.Id).ToHashSet();
        for (var index = 0; index < tagIds.Count; index++)
        {
            if (!known.Contains(tagIds[index]))
            {
                throw DmsTagErrors.Invalid(index);
            }
        }

        return [.. tagIds.Distinct()];
    }

    private async Task AttachCoreAsync(Guid documentId, IReadOnlyList<Guid> tagIds, CancellationToken cancellationToken)
    {
        foreach (var tagId in tagIds)
        {
            await documentTags.AddAsync(new DmsDocumentTag { DocumentId = documentId, TagId = tagId }, cancellationToken).ConfigureAwait(false);
        }
    }
}
