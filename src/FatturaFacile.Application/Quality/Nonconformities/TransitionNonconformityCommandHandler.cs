// <copyright file="TransitionNonconformityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Moves a non-conformity along the workflow.</summary>
/// <param name="book">The non-conformities.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TransitionNonconformityCommandHandler(NonconformityBook book, IUnitOfWork unitOfWork) : IRequestHandler<TransitionNonconformityCommand, NonconformityDto>
{
    /// <inheritdoc/>
    public Task<NonconformityDto> Handle(TransitionNonconformityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NonconformityDto> HandleCoreAsync(TransitionNonconformityCommand request, CancellationToken cancellationToken)
    {
        var record = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var to = request.To.Value!;
        if (!QualityVocabulary.TransitionsFrom(record.Status).Contains(to, StringComparer.Ordinal))
        {
            throw QualityErrors.TransitionNotAllowed(record.Status, to);
        }

        if (string.Equals(to, QualityVocabulary.Verification, StringComparison.Ordinal))
        {
            var actions = await book.ActionsAsync(record.Id, cancellationToken).ConfigureAwait(false);
            var pending = actions.Where(a => QualityVocabulary.PendingActionStatuses.Contains(a.Status, StringComparer.Ordinal)).Select(a => a.Number).ToList();
            if (pending.Count > 0)
            {
                throw QualityErrors.ActionsNotImplemented(string.Join(", ", pending));
            }
        }

        await book.Journal.MoveAsync(record, to, "QMS_NONCONFORMITY_" + to.ToUpperInvariant(), request.Notes.Value, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(record, cancellationToken).ConfigureAwait(false);
    }
}
