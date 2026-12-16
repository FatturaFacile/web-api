// <copyright file="PostFxRevaluationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Currencies.Settings;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>
/// Handles <see cref="PostFxRevaluationCommand"/> (Laravel "PostFxRevaluationHandler"): posts a draft revaluation to the ledger, once.
/// Idempotent: the same key on a posted revaluation answers it again, any other key on it is a conflict. A revaluation of the same day
/// made by the ledger open item service is a conflict as well, because the same positions would be revalued twice.
/// </summary>
/// <param name="store">The revaluation store.</param>
/// <param name="revaluations">The revaluations.</param>
/// <param name="ledgerRevaluations">The revaluations of the open items made by the ledger.</param>
/// <param name="reader">The settings reader.</param>
/// <param name="poster">The ledger poster.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PostFxRevaluationCommandHandler(
    CurrencyFxRevaluationStore store,
    IRepository<CurrencyFxRevaluation> revaluations,
    IRepository<FxRevaluation> ledgerRevaluations,
    CurrencySettingsReader reader,
    FxRevaluationPoster poster,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PostFxRevaluationCommand, CurrencyFxRevaluationDto>
{
    /// <inheritdoc/>
    public Task<CurrencyFxRevaluationDto> Handle(PostFxRevaluationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task AssertNoConflictAsync(CurrencyFxRevaluation revaluation, CancellationToken cancellationToken)
    {
        var day = revaluation.PeriodEnd;
        var id = revaluation.Id;
        var other = await revaluations.ListAsync(r => r.Id != id && r.PeriodEnd == day && r.Status == CurrencyRevaluationStatuses.Posted, cancellationToken).ConfigureAwait(false);
        var ledger = await ledgerRevaluations.ListAsync(r => r.RevaluationDate == day && r.JournalEntryId != null, cancellationToken).ConfigureAwait(false);
        if (other.Count > 0 || ledger.Count > 0)
        {
            throw FxRevaluationErrors.PeriodConflict(day);
        }
    }

    private async Task<CurrencyFxRevaluationDto> HandleCoreAsync(PostFxRevaluationCommand request, CancellationToken cancellationToken)
    {
        var key = request.RequestKey!.Trim();
        var revaluation = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(revaluation.Status, CurrencyRevaluationStatuses.Posted, StringComparison.Ordinal))
        {
            return string.Equals(revaluation.IdempotencyKey, key, StringComparison.Ordinal)
                ? await store.PresentAsync(revaluation, cancellationToken).ConfigureAwait(false)
                : throw FxRevaluationErrors.AlreadyPosted();
        }

        if (string.Equals(revaluation.Status, CurrencyRevaluationStatuses.Reversed, StringComparison.Ordinal))
        {
            throw FxRevaluationErrors.AlreadyReversed();
        }

        await AssertNoConflictAsync(revaluation, cancellationToken).ConfigureAwait(false);
        var lines = await store.LinesAsync(revaluation.Id, cancellationToken).ConfigureAwait(false);
        var settings = await reader.EffectiveAsync(cancellationToken).ConfigureAwait(false);
        revaluation.JournalEntryId = await poster.PostAsync(revaluation, lines, settings, cancellationToken).ConfigureAwait(false);
        revaluation.Status = CurrencyRevaluationStatuses.Posted;
        revaluation.PostedAt = clock.UtcNow;
        revaluation.PostedBy = currentUser.UserId;
        revaluation.IdempotencyKey = key;
        revaluations.Update(revaluation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(revaluation, cancellationToken).ConfigureAwait(false);
    }
}
