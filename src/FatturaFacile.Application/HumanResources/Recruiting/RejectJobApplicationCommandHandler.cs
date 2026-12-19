// <copyright file="RejectJobApplicationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="RejectJobApplicationCommand"/>.</summary>
/// <param name="stages">The stages.</param>
/// <param name="decider">Ends the application.</param>
/// <param name="protector">The protector the personal data were stored with.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectJobApplicationCommandHandler(IRepository<PipelineStage> stages, JobApplicationDecider decider, ISecretProtector protector, IUnitOfWork unitOfWork)
    : IRequestHandler<RejectJobApplicationCommand, JobApplicationDto>
{
    /// <inheritdoc/>
    public Task<JobApplicationDto> Handle(RejectJobApplicationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobApplicationDto> HandleCoreAsync(RejectJobApplicationCommand request, CancellationToken cancellationToken)
    {
        var application = await decider.ActiveAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await decider.CloseAsync(application, JobApplicationStatuses.Rejected, PipelineOutcomes.Rejected, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var stage = await stages.GetByIdAsync(application.PipelineStageId, cancellationToken).ConfigureAwait(false);
        return RecruitingViews.ApplicationOf(application, stage, protector);
    }
}
