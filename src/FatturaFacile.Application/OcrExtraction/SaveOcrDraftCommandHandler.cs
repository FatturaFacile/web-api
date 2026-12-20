// <copyright file="SaveOcrDraftCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OcrExtraction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Handles <see cref="SaveOcrDraftCommand"/>: the draft replaces the previous one and can be confirmed later.</summary>
/// <param name="jobs">The jobs.</param>
/// <param name="finder">The job finder.</param>
/// <param name="matcher">The supplier matcher.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveOcrDraftCommandHandler(
    IRepository<OcrExtractionJob> jobs,
    OcrJobFinder finder,
    OcrVendorMatcher matcher,
    OcrAudit audit,
    OcrJobPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveOcrDraftCommand, OcrJobDto>
{
    /// <inheritdoc/>
    public Task<OcrJobDto> Handle(SaveOcrDraftCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OcrJobDto> HandleCoreAsync(SaveOcrDraftCommand request, CancellationToken cancellationToken)
    {
        var job = await finder.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!OcrJobStatuses.Reviewable.Contains(job.Status, StringComparer.Ordinal))
        {
            throw OcrErrors.NotReviewable();
        }

        await matcher.RequireExistsAsync(request.Document.VendorId, cancellationToken).ConfigureAwait(false);
        job.DraftJson = OcrJson.WriteReviewed(request.Document);
        jobs.Update(job);
        await audit.AppendJobAsync(
            OcrAudit.DraftSaved,
            job,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["lines"] = request.Document.Lines?.Count ?? 0 },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(job);
    }
}
