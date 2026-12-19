// <copyright file="JobApplicationDecider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Moves applications through the pipeline and ends them; every move leaves an entry in the history of the application.</summary>
/// <param name="pipeline">The pipeline.</param>
/// <param name="events">The history of the applications.</param>
/// <param name="applications">The applications.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class JobApplicationDecider(
    RecruitingPipeline pipeline,
    IRepository<ApplicationStageEvent> events,
    IRepository<JobApplication> applications,
    ICurrentUserService currentUser,
    TimeProvider clock)
{
    /// <summary>Loads an application that is still in the pipeline.</summary>
    /// <param name="id">The application.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The application, tracked.</returns>
    /// <exception cref="EntityNotFoundException">The application does not exist.</exception>
    /// <exception cref="FieldRuleViolationException">The application has been decided already.</exception>
    public Task<JobApplication> ActiveAsync(Guid id, CancellationToken cancellationToken) => ActiveCoreAsync(id, cancellationToken);

    /// <summary>Puts an application in a stage that does not end it.</summary>
    /// <param name="application">The application.</param>
    /// <param name="stage">The stage.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task MoveAsync(JobApplication application, PipelineStage stage, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(application);
        ArgumentNullException.ThrowIfNull(stage);
        return MoveCoreAsync(application, stage, cancellationToken);
    }

    /// <summary>Ends an application: it takes the stage of the outcome, a date it is erased by (never before the end of the consent) and its status.</summary>
    /// <param name="application">The application.</param>
    /// <param name="status">The new status.</param>
    /// <param name="outcome">The outcome whose stage the application takes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CloseAsync(JobApplication application, string status, string outcome, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(application);
        return CloseCoreAsync(application, status, outcome, cancellationToken);
    }

    /// <summary>Records the entry of an application in a stage.</summary>
    /// <param name="application">The application.</param>
    /// <param name="stage">The stage.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(JobApplication application, PipelineStage stage, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(application);
        ArgumentNullException.ThrowIfNull(stage);
        return events.AddAsync(
            new ApplicationStageEvent
            {
                JobApplicationId = application.Id,
                PipelineStageId = stage.Id,
                ActorId = currentUser.UserId,
                OccurredAt = clock.GetUtcNow().UtcDateTime,
            },
            cancellationToken);
    }

    private async Task<JobApplication> ActiveCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var application = await applications.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw RecruitingErrors.ApplicationNotFound();
        return string.Equals(application.Status, JobApplicationStatuses.Active, StringComparison.Ordinal) ? application : throw RecruitingErrors.ApplicationAlreadyClosed();
    }

    private Task MoveCoreAsync(JobApplication application, PipelineStage stage, CancellationToken cancellationToken)
    {
        application.PipelineStageId = stage.Id;
        applications.Update(application);
        return RecordAsync(application, stage, cancellationToken);
    }

    private async Task CloseCoreAsync(JobApplication application, string status, string outcome, CancellationToken cancellationToken)
    {
        var stage = (await pipeline.StagesAsync(cancellationToken).ConfigureAwait(false)).First(x => string.Equals(x.Outcome, outcome, StringComparison.Ordinal));
        var retention = await pipeline.RetentionDateAsync(cancellationToken).ConfigureAwait(false);
        application.Status = status;
        application.PipelineStageId = stage.Id;
        application.DecidedAt = clock.GetUtcNow().UtcDateTime;
        application.RetentionUntil = application.ConsentUntil is { } consent && consent > retention ? consent : retention;
        applications.Update(application);
        await RecordAsync(application, stage, cancellationToken).ConfigureAwait(false);
    }
}
