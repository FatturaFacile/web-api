// <copyright file="DocumentRevisionReleaseGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Application.Plm.Revisions;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Refuses the release of a revision whose documents are still in draft or review.</summary>
/// <param name="documents">The documents.</param>
public sealed class DocumentRevisionReleaseGate(IRepository<TechnicalDocument> documents) : IRevisionReleaseGate
{
    /// <inheritdoc/>
    public async Task EnsureReleasableAsync(Guid revisionId, CancellationToken cancellationToken)
    {
        var pending = await documents.ListAsync(
            d => d.RevisionId == revisionId && (d.Status == PlmVocabulary.Draft || d.Status == PlmVocabulary.DocumentInReview),
            cancellationToken).ConfigureAwait(false);
        if (pending.Count > 0)
        {
            throw PlmErrors.DocumentsPendingApproval(string.Join(", ", pending.Select(d => d.Code).Order(StringComparer.Ordinal)));
        }
    }
}
