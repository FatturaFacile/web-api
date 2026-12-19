// <copyright file="CreateJobApplicationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="CreateJobApplicationCommand"/>.</summary>
/// <param name="postings">The postings.</param>
/// <param name="applications">The applications.</param>
/// <param name="pipeline">The pipeline.</param>
/// <param name="decider">Records the entry in the first stage.</param>
/// <param name="protector">The protector the personal data are stored with.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateJobApplicationCommandHandler(
    IRepository<JobPosting> postings,
    IRepository<JobApplication> applications,
    RecruitingPipeline pipeline,
    JobApplicationDecider decider,
    ISecretProtector protector,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateJobApplicationCommand, JobApplicationDto>
{
    /// <inheritdoc/>
    public Task<JobApplicationDto> Handle(CreateJobApplicationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobApplicationDto> HandleCoreAsync(CreateJobApplicationCommand request, CancellationToken cancellationToken)
    {
        var posting = await postings.GetByIdAsync(request.JobPostingId.Value!.Value, cancellationToken).ConfigureAwait(false) ?? throw RecruitingErrors.PostingNotFound();
        if (!string.Equals(posting.Status, JobPostingStatuses.Open, StringComparison.Ordinal))
        {
            throw RecruitingErrors.PostingNotOpen();
        }

        var stage = (await pipeline.StagesAsync(cancellationToken).ConfigureAwait(false))[0];
        var application = new JobApplication
        {
            JobPostingId = posting.Id,
            PipelineStageId = stage.Id,
            FirstName = protector.Protect(request.FirstName.Value!.Trim()),
            LastName = protector.Protect(request.LastName.Value!.Trim()),
            Email = protector.Protect(request.Email.Value!.Trim()),
            Phone = request.Phone.Or(fallback: null) is { } phone ? protector.Protect(phone) : null,
            CoverNote = request.CoverNote.Or(fallback: null) is { } note ? protector.Protect(note) : null,
            Source = request.Source.Or(fallback: null),
            ConsentUntil = request.ConsentUntil.Or(fallback: null),
        };
        await applications.AddAsync(application, cancellationToken).ConfigureAwait(false);
        await decider.RecordAsync(application, stage, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RecruitingViews.ApplicationOf(application, stage, protector);
    }
}
