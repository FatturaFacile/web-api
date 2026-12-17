// <copyright file="UpdateEightDActionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Handles <see cref="UpdateEightDActionCommand"/>, keeping the CAPA action of the quality module in step.</summary>
/// <param name="book">The book.</param>
/// <param name="actions">The actions.</param>
/// <param name="mirrors">The CAPA actions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateEightDActionCommandHandler(EightDBook book, IRepository<QmcEightDAction> actions, IRepository<QualityCapaAction> mirrors, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateEightDActionCommand, EightDActionDto>
{
    /// <inheritdoc/>
    public Task<EightDActionDto> Handle(UpdateEightDActionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EightDActionDto> HandleCoreAsync(UpdateEightDActionCommand request, CancellationToken cancellationToken)
    {
        _ = await book.RequireActiveAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var action = await book.RequirePendingActionAsync(request.Id, request.ActionId, cancellationToken).ConfigureAwait(false);
        action.Title = request.Title.Or(action.Title)!;
        action.Description = request.Description.Or(action.Description);
        action.AssigneeId = request.AssigneeId.Or(action.AssigneeId);
        action.TargetDate = request.TargetDate.Or(action.TargetDate);
        action.EvidenceDocumentId = request.EvidenceDocumentId.Or(action.EvidenceDocumentId);
        action.EvidenceNotes = request.EvidenceNotes.Or(action.EvidenceNotes);
        action.Status = request.Status.Value ?? action.Status;
        actions.Update(action);

        var mirror = action.CapaActionId is { } id ? await mirrors.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        if (mirror is not null)
        {
            await SyncAsync(mirror, request, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(action, await book.Records.TodayAsync(cancellationToken).ConfigureAwait(false));
    }

    private async Task SyncAsync(QualityCapaAction mirror, UpdateEightDActionCommand request, CancellationToken cancellationToken)
    {
        if (QualityVocabulary.PendingActionStatuses.Contains(mirror.Status, StringComparer.Ordinal))
        {
            mirror.Title = request.Title.Value ?? mirror.Title;
            mirror.Description = request.Description.Value ?? mirror.Description;
            mirror.OwnerId = request.AssigneeId.Value ?? mirror.OwnerId;
            mirror.DueDate = request.TargetDate.Value ?? mirror.DueDate;
            mirrors.Update(mirror);
        }

        if (string.Equals(request.Status.Value, "in_progress", StringComparison.Ordinal) && string.Equals(mirror.Status, QualityVocabulary.Open, StringComparison.Ordinal))
        {
            _ = await book.Capa.MoveAsync(mirror, [QualityVocabulary.Open], QualityVocabulary.InProgress, "QMS_CAPA_STARTED", cancellationToken).ConfigureAwait(false);
        }

        if (string.Equals(request.Status.Value, QmcVocabulary.Cancelled, StringComparison.Ordinal)
            && !QualityVocabulary.SettledActionStatuses.Contains(mirror.Status, StringComparer.Ordinal))
        {
            _ = await book.Capa.MoveAsync(mirror, [mirror.Status], QualityVocabulary.Cancelled, "QMS_CAPA_CANCELLED", cancellationToken).ConfigureAwait(false);
        }
    }
}
