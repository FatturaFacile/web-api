// <copyright file="CompleteCapaActionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Handles <see cref="CompleteCapaActionCommand"/>.</summary>
/// <param name="book">The actions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CompleteCapaActionCommandHandler(CapaBook book, IUnitOfWork unitOfWork) : IRequestHandler<CompleteCapaActionCommand, CapaActionDto>
{
    /// <inheritdoc/>
    public Task<CapaActionDto> Handle(CompleteCapaActionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CapaActionDto> HandleCoreAsync(CompleteCapaActionCommand request, CancellationToken cancellationToken)
    {
        var action = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var today = await book.Records.TodayAsync(cancellationToken).ConfigureAwait(false);
        action.EffectivenessCheckDueDate = request.EffectivenessCheckDueDate.Value
            ?? (action.VerificationDelayDays is { } delay ? today.AddDays(delay) : action.EffectivenessCheckDueDate);
        action.ImplementationNotes = request.ImplementationNotes.Value ?? action.ImplementationNotes;
        action.CompletedAt = book.Records.UtcNow;
        action.CompletedBy = book.Records.UserId;
        _ = await book.MoveAsync(action, [QualityVocabulary.Open, QualityVocabulary.InProgress], QualityVocabulary.Completed, "QMS_CAPA_COMPLETED", cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(action, cancellationToken).ConfigureAwait(false);
    }
}
