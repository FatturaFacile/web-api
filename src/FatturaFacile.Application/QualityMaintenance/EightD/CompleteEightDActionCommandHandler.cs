// <copyright file="CompleteEightDActionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Handles <see cref="CompleteEightDActionCommand"/>, completing the CAPA action of the quality module too.</summary>
/// <param name="book">The book.</param>
/// <param name="actions">The actions.</param>
/// <param name="mirrors">The CAPA actions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CompleteEightDActionCommandHandler(EightDBook book, IRepository<QmcEightDAction> actions, IRepository<QualityCapaAction> mirrors, IUnitOfWork unitOfWork)
    : IRequestHandler<CompleteEightDActionCommand, EightDActionDto>
{
    /// <inheritdoc/>
    public Task<EightDActionDto> Handle(CompleteEightDActionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EightDActionDto> HandleCoreAsync(CompleteEightDActionCommand request, CancellationToken cancellationToken)
    {
        _ = await book.RequireActiveAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var action = await book.RequirePendingActionAsync(request.Id, request.ActionId, cancellationToken).ConfigureAwait(false);
        action.Status = "done";
        action.CompletedAt = book.Records.UtcNow;
        action.EvidenceDocumentId = request.EvidenceDocumentId.Value ?? action.EvidenceDocumentId;
        action.EvidenceNotes = request.EvidenceNotes.Value ?? action.EvidenceNotes;
        actions.Update(action);

        var mirror = action.CapaActionId is { } id ? await mirrors.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        if (mirror is not null && QualityVocabulary.PendingActionStatuses.Contains(mirror.Status, StringComparer.Ordinal))
        {
            mirror.CompletedAt = action.CompletedAt;
            mirror.CompletedBy = book.Records.UserId;
            _ = await book.Capa.MoveAsync(mirror, [mirror.Status], QualityVocabulary.Completed, "QMS_CAPA_COMPLETED", cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(action, await book.Records.TodayAsync(cancellationToken).ConfigureAwait(false));
    }
}
