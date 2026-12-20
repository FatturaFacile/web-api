// <copyright file="ConfirmOcrExtractionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.OcrExtraction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>
/// Handles <see cref="ConfirmOcrExtractionCommand"/>: a job that waits for a review is confirmed with the document the reviewer
/// checked; the module that handles the category of the document turns it into its record.
/// </summary>
/// <param name="jobs">The jobs.</param>
/// <param name="finder">The job finder.</param>
/// <param name="matcher">The supplier matcher.</param>
/// <param name="targets">The modules that create the records of confirmed documents.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConfirmOcrExtractionCommandHandler(
    IRepository<OcrExtractionJob> jobs,
    OcrJobFinder finder,
    OcrVendorMatcher matcher,
    IEnumerable<IOcrConfirmationTarget> targets,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    OcrAudit audit,
    OcrJobPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ConfirmOcrExtractionCommand, OcrJobDto>
{
    /// <inheritdoc/>
    public Task<OcrJobDto> Handle(ConfirmOcrExtractionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OcrJobDto> HandleCoreAsync(ConfirmOcrExtractionCommand request, CancellationToken cancellationToken)
    {
        var job = await finder.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!OcrJobStatuses.Reviewable.Contains(job.Status, StringComparer.Ordinal))
        {
            throw OcrErrors.NotReviewable();
        }

        var document = request.Document;
        await matcher.RequireExistsAsync(document.VendorId, cancellationToken).ConfigureAwait(false);
        var category = document.Category ?? job.DocumentCategory;
        job.DocumentCategory = category;
        job.VendorId = document.VendorId ?? job.VendorId;
        job.ReviewedJson = OcrJson.WriteReviewed(document);
        job.Status = OcrJobStatuses.Confirmed;
        job.ConfirmedByUserId = currentUser.UserId ?? throw new ForbiddenAccessException("ocr_job_confirm_forbidden", "Nobody is signed in.");
        job.ConfirmedAt = clock.UtcNow;
        var target = targets.FirstOrDefault(t => t.Handles(category));
        if (target is not null)
        {
            var created = await target.CreateAsync(job, document, cancellationToken).ConfigureAwait(false);
            job.ResultingEntityType = created.EntityType;
            job.ResultingEntityId = created.EntityId;
        }

        jobs.Update(job);
        await audit.AppendJobAsync(
            OcrAudit.Confirmed,
            job,
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["document_category"] = category,
                ["vendor_id"] = job.VendorId,
                ["resulting_entity_type"] = job.ResultingEntityType,
                ["resulting_entity_id"] = job.ResultingEntityId,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(job);
    }
}
