// <copyright file="ReverseFxRevaluationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>
/// Handles <see cref="ReverseFxRevaluationCommand"/> (Laravel "ReverseFxRevaluationHandler"): so that every period is revalued again
/// from the historical book values, the entry is reversed after the period end. Idempotent: a reversed revaluation answers as it is;
/// a draft cannot be reversed.
/// </summary>
/// <param name="store">The revaluation store.</param>
/// <param name="revaluations">The revaluations.</param>
/// <param name="ledger">The ledger poster.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReverseFxRevaluationCommandHandler(
    CurrencyFxRevaluationStore store,
    IRepository<CurrencyFxRevaluation> revaluations,
    LedgerSourcePoster ledger,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReverseFxRevaluationCommand, CurrencyFxRevaluationDto>
{
    private const string Reason = "FX revaluation reversal";

    /// <inheritdoc/>
    public Task<CurrencyFxRevaluationDto> Handle(ReverseFxRevaluationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CurrencyFxRevaluationDto> HandleCoreAsync(ReverseFxRevaluationCommand request, CancellationToken cancellationToken)
    {
        var revaluation = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(revaluation.Status, CurrencyRevaluationStatuses.Reversed, StringComparison.Ordinal))
        {
            return await store.PresentAsync(revaluation, cancellationToken).ConfigureAwait(false);
        }

        if (!string.Equals(revaluation.Status, CurrencyRevaluationStatuses.Posted, StringComparison.Ordinal))
        {
            throw FxRevaluationErrors.NotPosted();
        }

        var date = request.ReversalDate ?? revaluation.ReverseOn ?? revaluation.PeriodEnd.AddDays(1);
        if (date <= revaluation.PeriodEnd)
        {
            throw FxRevaluationErrors.ReversalDateInvalid(revaluation.PeriodEnd);
        }

        if (revaluation.JournalEntryId is { } entry)
        {
            revaluation.ReversalJournalEntryId = (await ledger.ReverseAsync(entry, date, Reason, cancellationToken).ConfigureAwait(false)).Entry.Id;
        }

        revaluation.Status = CurrencyRevaluationStatuses.Reversed;
        revaluation.ReversedAt = clock.UtcNow;
        revaluation.ReverseOn = date;
        revaluations.Update(revaluation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(revaluation, cancellationToken).ConfigureAwait(false);
    }
}
