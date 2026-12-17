// <copyright file="UpdateCapaActionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Handles <see cref="UpdateCapaActionCommand"/>.</summary>
/// <param name="book">The actions.</param>
/// <param name="actions">The action repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateCapaActionCommandHandler(CapaBook book, IRepository<QualityCapaAction> actions, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateCapaActionCommand, CapaActionDto>
{
    /// <inheritdoc/>
    public Task<CapaActionDto> Handle(UpdateCapaActionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CapaActionDto> HandleCoreAsync(UpdateCapaActionCommand request, CancellationToken cancellationToken)
    {
        var action = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!QualityVocabulary.PendingActionStatuses.Contains(action.Status, StringComparer.Ordinal))
        {
            throw QualityErrors.ActionLocked(action.Status);
        }

        await book.EnsureAnalysisBelongsAsync(request.RootCauseAnalysisId.Value, action.NonconformityId, cancellationToken).ConfigureAwait(false);
        action.Title = request.Title.Or(action.Title)!;
        action.Description = request.Description.Or(action.Description);
        action.OwnerId = request.OwnerId.Value ?? action.OwnerId;
        action.DueDate = request.DueDate.Value ?? action.DueDate;
        action.EffectivenessCheckDueDate = request.EffectivenessCheckDueDate.Or(action.EffectivenessCheckDueDate);
        action.RootCauseAnalysisId = request.RootCauseAnalysisId.Or(action.RootCauseAnalysisId);
        action.ImplementationNotes = request.ImplementationNotes.Or(action.ImplementationNotes);
        action.VerificationCriteria = request.VerificationCriteria.Or(action.VerificationCriteria);
        action.VerificationDelayDays = request.VerificationDelayDays.Or(action.VerificationDelayDays);
        actions.Update(action);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(action, cancellationToken).ConfigureAwait(false);
    }
}
