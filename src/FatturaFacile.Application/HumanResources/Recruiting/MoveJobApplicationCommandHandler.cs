// <copyright file="MoveJobApplicationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="MoveJobApplicationCommand"/>.</summary>
/// <param name="stages">The stages.</param>
/// <param name="decider">Moves the application.</param>
/// <param name="protector">The protector the personal data were stored with.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MoveJobApplicationCommandHandler(IRepository<PipelineStage> stages, JobApplicationDecider decider, ISecretProtector protector, IUnitOfWork unitOfWork)
    : IRequestHandler<MoveJobApplicationCommand, JobApplicationDto>
{
    /// <inheritdoc/>
    public Task<JobApplicationDto> Handle(MoveJobApplicationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobApplicationDto> HandleCoreAsync(MoveJobApplicationCommand request, CancellationToken cancellationToken)
    {
        var application = await decider.ActiveAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var stage = await stages.GetByIdAsync(request.PipelineStageId.Value!.Value, cancellationToken).ConfigureAwait(false) ?? throw RecruitingErrors.StageClosesApplication();
        if (stage.Outcome is not null)
        {
            throw RecruitingErrors.StageClosesApplication();
        }

        await decider.MoveAsync(application, stage, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RecruitingViews.ApplicationOf(application, stage, protector);
    }
}
