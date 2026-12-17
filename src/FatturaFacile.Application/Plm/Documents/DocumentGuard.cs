// <copyright file="DocumentGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Loads documents and keeps obsolete ones, and those of closed revisions, frozen.</summary>
/// <param name="documents">The documents.</param>
/// <param name="revisions">The revisions.</param>
public sealed class DocumentGuard(IRepository<TechnicalDocument> documents, IRepository<ItemRevision> revisions)
{
    /// <summary>Loads a document.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The found document.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The document does not exist.</exception>
    public async Task<TechnicalDocument> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await documents.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PlmErrors.DocumentNotFound();

    /// <summary>Loads a document that can still be changed.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The editable document.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The document is frozen.</exception>
    public async Task<TechnicalDocument> GetEditableAsync(Guid id, CancellationToken cancellationToken)
    {
        var document = await GetAsync(id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(document.Status, PlmVocabulary.Obsolete, StringComparison.Ordinal))
        {
            throw PlmErrors.DocumentObsolete();
        }

        var locked = document.RevisionId is { } revisionId
            && await revisions.GetByIdAsync(revisionId, cancellationToken).ConfigureAwait(false) is { } revision
            && !string.Equals(revision.Status, PlmVocabulary.Draft, StringComparison.Ordinal);
        return locked ? throw PlmErrors.DocumentRevisionLocked() : document;
    }
}
