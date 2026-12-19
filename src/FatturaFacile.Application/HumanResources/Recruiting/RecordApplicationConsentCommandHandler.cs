// <copyright file="RecordApplicationConsentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="RecordApplicationConsentCommand"/>.</summary>
/// <param name="applications">The applications.</param>
/// <param name="stages">The stages.</param>
/// <param name="protector">The protector the personal data were stored with.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordApplicationConsentCommandHandler(IRepository<JobApplication> applications, IRepository<PipelineStage> stages, ISecretProtector protector, IUnitOfWork unitOfWork)
    : IRequestHandler<RecordApplicationConsentCommand, JobApplicationDto>
{
    /// <inheritdoc/>
    public Task<JobApplicationDto> Handle(RecordApplicationConsentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobApplicationDto> HandleCoreAsync(RecordApplicationConsentCommand request, CancellationToken cancellationToken)
    {
        var application = await applications.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RecruitingErrors.ApplicationNotFound();
        var until = request.ConsentUntil.Value!.Value;
        application.ConsentUntil = until;
        application.RetentionUntil = application.RetentionUntil is { } retention && retention >= until ? retention : until;
        applications.Update(application);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var stage = await stages.GetByIdAsync(application.PipelineStageId, cancellationToken).ConfigureAwait(false);
        return RecruitingViews.ApplicationOf(application, stage, protector);
    }
}
