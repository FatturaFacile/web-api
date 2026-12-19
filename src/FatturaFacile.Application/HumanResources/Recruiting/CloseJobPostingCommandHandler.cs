// <copyright file="CloseJobPostingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="CloseJobPostingCommand"/>.</summary>
/// <param name="postings">The postings.</param>
/// <param name="applications">The applications.</param>
/// <param name="pipeline">The pipeline.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloseJobPostingCommandHandler(IRepository<JobPosting> postings, IRepository<JobApplication> applications, RecruitingPipeline pipeline, IUnitOfWork unitOfWork)
    : IRequestHandler<CloseJobPostingCommand, JobPostingDto>
{
    /// <inheritdoc/>
    public Task<JobPostingDto> Handle(CloseJobPostingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobPostingDto> HandleCoreAsync(CloseJobPostingCommand request, CancellationToken cancellationToken)
    {
        var posting = await postings.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RecruitingErrors.PostingNotFound();
        posting.Status = JobPostingStatuses.Closed;
        postings.Update(posting);
        var retention = await pipeline.RetentionDateAsync(cancellationToken).ConfigureAwait(false);
        var postingId = posting.Id;
        var open = await applications.ListAsync(x => x.JobPostingId == postingId && x.Status == JobApplicationStatuses.Active && x.RetentionUntil == null, cancellationToken).ConfigureAwait(false);
        foreach (var application in open)
        {
            application.RetentionUntil = retention;
            applications.Update(application);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RecruitingViews.PostingOf(posting);
    }
}
