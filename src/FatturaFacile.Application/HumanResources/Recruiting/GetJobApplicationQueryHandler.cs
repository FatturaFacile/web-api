// <copyright file="GetJobApplicationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="GetJobApplicationQuery"/>.</summary>
/// <param name="applications">The applications.</param>
/// <param name="stages">The stages.</param>
/// <param name="events">The history of the applications.</param>
/// <param name="notes">The interview notes.</param>
/// <param name="protector">The protector the personal data were stored with.</param>
public sealed class GetJobApplicationQueryHandler(
    IRepository<JobApplication> applications,
    IRepository<PipelineStage> stages,
    IRepository<ApplicationStageEvent> events,
    IRepository<InterviewNote> notes,
    ISecretProtector protector) : IRequestHandler<GetJobApplicationQuery, JobApplicationDto>
{
    /// <inheritdoc/>
    public Task<JobApplicationDto> Handle(GetJobApplicationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobApplicationDto> HandleCoreAsync(GetJobApplicationQuery request, CancellationToken cancellationToken)
    {
        var application = await applications.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RecruitingErrors.ApplicationNotFound();
        var id = application.Id;
        var stage = await stages.GetByIdAsync(application.PipelineStageId, cancellationToken).ConfigureAwait(false);
        var history = (await events.ListAsync(x => x.JobApplicationId == id, cancellationToken).ConfigureAwait(false))
            .OrderBy(x => x.OccurredAt).ThenBy(x => x.Id).Select(RecruitingViews.EventOf).ToList();
        var written = (await notes.ListAsync(x => x.JobApplicationId == id, cancellationToken).ConfigureAwait(false))
            .OrderBy(x => x.CreatedAt).ThenBy(x => x.Id).Select(x => RecruitingViews.NoteOf(x, protector)).ToList();
        return RecruitingViews.ApplicationOf(application, stage, protector, history, written);
    }
}
