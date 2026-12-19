// <copyright file="MoveCandidateApplicationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>
/// Handles <see cref="MoveCandidateApplicationCommand"/>: a stage the company switched off is refused, hiring has its own action, and rejecting records the reason.
/// The e-mails of the stages and the domain events are not ported.
/// </summary>
/// <param name="finder">Finds the application.</param>
/// <param name="applications">The candidate applications.</param>
/// <param name="stages">Moves the application.</param>
/// <param name="reader">Reads the recruiting settings.</param>
/// <param name="loader">Shows the application.</param>
/// <param name="protector">Protects the personal data.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MoveCandidateApplicationCommandHandler(
    CandidateFinder finder,
    IRepository<CandidateApplication> applications,
    CandidateStages stages,
    RecruitingConfigurationReader reader,
    CandidateLoader loader,
    ISecretProtector protector,
    IUnitOfWork unitOfWork) : IRequestHandler<MoveCandidateApplicationCommand, CandidateApplicationDto>
{
    /// <inheritdoc/>
    public Task<CandidateApplicationDto> Handle(MoveCandidateApplicationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CandidateApplicationDto> HandleCoreAsync(MoveCandidateApplicationCommand request, CancellationToken cancellationToken)
    {
        var application = await finder.FindEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var target = request.Stage.Value!;
        if (!string.Equals(application.Stage, target, StringComparison.Ordinal))
        {
            if (!CandidateStageRules.CanMove(application.Stage, target))
            {
                throw CandidateErrors.InvalidTransition(application.Stage, target);
            }

            if (!RecruitingStageSwitches.IsEnabled((await reader.RowAsync(cancellationToken).ConfigureAwait(false))?.Pipeline, target))
            {
                throw CandidateErrors.StageDisabled(target);
            }

            var rejected = string.Equals(target, ApplicationStages.Rejected, StringComparison.Ordinal);
            application.RejectionReasonCode = rejected ? request.RejectionReasonCode.Value : null;
            application.RejectionNote = rejected && request.RejectionNote.Or(fallback: null) is { Length: > 0 } note ? protector.Protect(note) : null;
            await stages.EnterAsync(application, target, request.Note.Or(fallback: null), cancellationToken).ConfigureAwait(false);
        }

        if (request.BoardPosition.Or(fallback: null) is { } position)
        {
            await stages.PlaceAsync(application, position, cancellationToken).ConfigureAwait(false);
        }

        applications.Update(application);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await loader.DetailAsync(application, cancellationToken).ConfigureAwait(false);
    }
}
