// <copyright file="RejectOcrExtractionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OcrExtraction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Handles <see cref="RejectOcrExtractionCommand"/>: a job that was confirmed or rejected is final.</summary>
/// <param name="jobs">The jobs.</param>
/// <param name="finder">The job finder.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectOcrExtractionCommandHandler(
    IRepository<OcrExtractionJob> jobs,
    OcrJobFinder finder,
    OcrAudit audit,
    OcrJobPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RejectOcrExtractionCommand, OcrJobDto>
{
    /// <inheritdoc/>
    public Task<OcrJobDto> Handle(RejectOcrExtractionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OcrJobDto> HandleCoreAsync(RejectOcrExtractionCommand request, CancellationToken cancellationToken)
    {
        var job = await finder.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (OcrJobStatuses.IsFinal(job.Status))
        {
            throw OcrErrors.Closed();
        }

        job.Status = OcrJobStatuses.Rejected;
        job.RejectionReason = request.Reason!.Trim();
        jobs.Update(job);
        await audit.AppendJobAsync(
            OcrAudit.Rejected,
            job,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = job.RejectionReason },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(job);
    }
}
