// <copyright file="RerunOcrExtractionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.OcrExtraction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Handles <see cref="RerunOcrExtractionCommand"/>: the draft of the reviewer is kept, a job that was confirmed or rejected is final.</summary>
/// <param name="jobs">The jobs.</param>
/// <param name="documents">The documents.</param>
/// <param name="finder">The job finder.</param>
/// <param name="pipeline">The engines.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RerunOcrExtractionCommandHandler(
    IRepository<OcrExtractionJob> jobs,
    IRepository<DmsDocument> documents,
    OcrJobFinder finder,
    OcrPipeline pipeline,
    OcrAudit audit,
    OcrJobPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RerunOcrExtractionCommand, OcrJobDto>
{
    /// <inheritdoc/>
    public Task<OcrJobDto> Handle(RerunOcrExtractionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OcrJobDto> HandleCoreAsync(RerunOcrExtractionCommand request, CancellationToken cancellationToken)
    {
        var job = await finder.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (OcrJobStatuses.IsFinal(job.Status))
        {
            throw OcrErrors.Closed();
        }

        var document = await documents.GetByIdAsync(job.DmsDocumentId, cancellationToken).ConfigureAwait(false) ?? throw OcrErrors.DocumentNotFound();
        await pipeline.RunAsync(job, document, cancellationToken).ConfigureAwait(false);
        jobs.Update(job);
        await audit.AppendJobAsync(
            OcrAudit.Rerun,
            job,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = job.Status, ["attempts"] = job.Attempts, ["ocr_provider_used"] = job.OcrProviderUsed },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(job);
    }
}
