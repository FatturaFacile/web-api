// <copyright file="DmsExtractionFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Finds the extractions whose document the viewer may see.</summary>
/// <param name="extractions">The extractions.</param>
/// <param name="documents">The documents.</param>
/// <param name="access">The access rules.</param>
public sealed class DmsExtractionFinder(IRepository<DmsExtraction> extractions, IRepository<DmsDocument> documents, DmsAccess access)
{
    /// <summary>Finds an extraction that waits for a decision, with its document.</summary>
    /// <param name="id">The extraction.</param>
    /// <param name="viewer">Who asks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The extraction and its document.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The extraction does not exist or its document is not visible.</exception>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The extraction was decided already or has no fields.</exception>
    public Task<(DmsExtraction Extraction, DmsDocument Document)> RequirePendingAsync(Guid id, DmsViewer viewer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(viewer);
        return RequirePendingCoreAsync(id, viewer, cancellationToken);
    }

    private static (DmsExtraction Extraction, DmsDocument Document) Pending(DmsExtraction extraction, DmsDocument document) =>
        string.Equals(extraction.Status, DmsExtractionStatuses.Proposed, StringComparison.Ordinal)
            ? (extraction, document)
            : throw DmsDocumentErrors.ExtractionNotPending();

    private async Task<(DmsExtraction Extraction, DmsDocument Document)> RequirePendingCoreAsync(Guid id, DmsViewer viewer, CancellationToken cancellationToken)
    {
        var extraction = await extractions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DmsDocumentErrors.ExtractionNotFound();
        var document = await documents.GetByIdAsync(extraction.DocumentId, cancellationToken).ConfigureAwait(false);
        var visible = document is not null && await access.CanSeeDocumentAsync(document.Id, viewer, cancellationToken).ConfigureAwait(false);
        return visible ? Pending(extraction, document!) : throw DmsDocumentErrors.ExtractionNotFound();
    }
}
