// <copyright file="DmsOcrJobFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Finds the OCR jobs whose document the viewer may see.</summary>
/// <param name="jobs">The OCR jobs.</param>
/// <param name="documents">The documents.</param>
/// <param name="access">The access rules.</param>
public sealed class DmsOcrJobFinder(IRepository<DmsOcrJob> jobs, IRepository<DmsDocument> documents, DmsAccess access)
{
    /// <summary>Finds a job and its document.</summary>
    /// <param name="id">The job.</param>
    /// <param name="viewer">Who asks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The job and its document.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The job does not exist or its document is not visible.</exception>
    public Task<(DmsOcrJob Job, DmsDocument Document)> RequireAsync(Guid id, DmsViewer viewer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(viewer);
        return RequireCoreAsync(id, viewer, cancellationToken);
    }

    private async Task<(DmsOcrJob Job, DmsDocument Document)> RequireCoreAsync(Guid id, DmsViewer viewer, CancellationToken cancellationToken)
    {
        var job = await jobs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DmsDocumentErrors.OcrJobNotFound();
        var document = await documents.GetByIdAsync(job.DocumentId, cancellationToken).ConfigureAwait(false);
        return document is not null && await access.CanSeeDocumentAsync(document.Id, viewer, cancellationToken).ConfigureAwait(false)
            ? (job, document)
            : throw DmsDocumentErrors.OcrJobNotFound();
    }
}
