// <copyright file="ScheduledReversalService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Automatic reversal (storno automatico) of the entries posted with a reversal date (Laravel "ScheduledReversalService"): on or after
/// that date the entry is reversed through the posting service, dated on the reversal date itself, so the reversal lands in the period
/// of that date. An entry is reversed once only: afterwards its status is reversed. The reversal of the entry of an accrual or deferral is
/// also linked to its accrual. Callers run it inside a transaction.
/// </summary>
/// <param name="entries">The journal repository.</param>
/// <param name="posting">The posting service.</param>
/// <param name="actor">The signed-in user and the clock.</param>
/// <param name="accruals">The accrual repository.</param>
public sealed class ScheduledReversalService(IRepository<JournalEntry> entries, JournalPostingService posting, ClosingActor actor, IRepository<Accrual> accruals)
{
    /// <summary>
    /// The reason written on an automatic reversal.
    /// </summary>
    public const string Reason = "Automatic reversal";

    /// <summary>
    /// Reverses every posted entry whose reversal date is on or before the given day. A reversal that cannot be posted (missing or
    /// closed period) is reported and the others go on.
    /// </summary>
    /// <param name="asOf">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reversals that were posted and the failures.</returns>
    public async Task<ReversalRunResult> ProcessDueAsync(DateOnly asOf, CancellationToken cancellationToken)
    {
        var due = (await entries.ListAsync(e => e.Status == JournalStatuses.Posted && e.AutoReverseOn != null && e.AutoReverseOn <= asOf, cancellationToken).ConfigureAwait(false))
            .OrderBy(e => e.AutoReverseOn)
            .ToList();
        var reversed = new List<Guid>();
        var failed = new List<ReversalRunFailure>();
        foreach (var entry in due)
        {
            try
            {
                var reversal = await posting.ReverseAsync(entry.Id, entry.AutoReverseOn!.Value, Reason, actor.Id, cancellationToken).ConfigureAwait(false);
                await LinkAccrualAsync(entry, reversal.Entry.Id, cancellationToken).ConfigureAwait(false);
                reversed.Add(reversal.Entry.Id);
            }
            catch (DomainException exception)
            {
                failed.Add(new ReversalRunFailure(entry.Id, exception.Message));
            }
        }

        return new ReversalRunResult(reversed, failed);
    }

    private async Task LinkAccrualAsync(JournalEntry entry, Guid reversalId, CancellationToken cancellationToken)
    {
        if (!string.Equals(entry.SourceDocumentType, JournalTypes.AccrualSource, StringComparison.Ordinal) || entry.SourceDocumentId is not { } accrualId)
        {
            return;
        }

        var accrual = await accruals.GetByIdAsync(accrualId, cancellationToken).ConfigureAwait(false);
        if (accrual is not null)
        {
            accrual.MarkReversed(reversalId);
            accruals.Update(accrual);
        }
    }
}
