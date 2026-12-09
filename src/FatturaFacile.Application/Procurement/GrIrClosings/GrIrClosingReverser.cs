// <copyright file="GrIrClosingReverser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Reverses the accrual of a GR/IR closing (Laravel "GrIrPeriodClosingService::reverse"), by default on its reversal date (the
/// first day of the next period). The accrual entry is reversed in the general ledger on that date (see <see cref="GrIrJournalPoster"/>).
/// </summary>
/// <param name="runs">The closings.</param>
/// <param name="journal">The ledger entries of the closings.</param>
/// <param name="context">The clock of the tenant.</param>
public sealed class GrIrClosingReverser(IRepository<GrIrClosingRun> runs, IGrIrJournalPoster journal, FulfilmentContext context)
{
    /// <summary>
    /// Reverses the accrual; the changes are saved by the caller.
    /// </summary>
    /// <param name="run">The tracked closing.</param>
    /// <param name="reason">The reason, or <see langword="null"/>.</param>
    /// <param name="reversalDate">The day of the reversal, or <see langword="null"/> for the planned one.</param>
    /// <param name="user">The user who reverses it, or <see langword="null"/> for the automatic reversal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the closing is reversed.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The closing has no accrual to reverse, was already reversed, the date is not after the period end or the ledger refuses the reversal (422).</exception>
    public Task ReverseAsync(GrIrClosingRun run, string? reason, DateOnly? reversalDate, Guid? user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return ReverseCoreAsync(run, reason, reversalDate, user, cancellationToken);
    }

    /// <summary>
    /// Reverses the accrual when its date has come; a closing that is not pending or not due is left as it is, and so is one the
    /// ledger cannot reverse yet (the fiscal period of the next month is missing or locked).
    /// </summary>
    /// <param name="run">The tracked closing.</param>
    /// <param name="today">The current day of the tenant.</param>
    /// <param name="user">The user who triggered it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the closing is reversed, if it was due.</returns>
    public Task ReverseWhenDueAsync(GrIrClosingRun run, DateOnly today, Guid? user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return !string.Equals(run.ReversalStatus, GrIrClosingStatuses.ReversalPending, StringComparison.Ordinal) || run.ReversalDate > today
            ? Task.CompletedTask
            : ReverseOrLeavePendingAsync(run, user, cancellationToken);
    }

    private async Task ReverseOrLeavePendingAsync(GrIrClosingRun run, Guid? user, CancellationToken cancellationToken)
    {
        try
        {
            await ReverseCoreAsync(run, reason: null, reversalDate: null, user, cancellationToken).ConfigureAwait(false);
        }
        catch (RequestValidationException)
        {
            // The reversal stays pending; it can be posted later with the reverse route.
        }
    }

    private async Task ReverseCoreAsync(GrIrClosingRun run, string? reason, DateOnly? reversalDate, Guid? user, CancellationToken cancellationToken)
    {
        if (string.Equals(run.ReversalStatus, GrIrClosingStatuses.ReversalNotRequired, StringComparison.Ordinal))
        {
            throw ProcurementErrors.RuleViolation("status", "This closing has no accrual to reverse.");
        }

        if (string.Equals(run.ReversalStatus, GrIrClosingStatuses.ReversalPosted, StringComparison.Ordinal))
        {
            throw ProcurementErrors.RuleViolation("status", "This closing was already reversed.");
        }

        var date = reversalDate ?? run.ReversalDate;
        if (date <= run.PeriodEnd)
        {
            throw ProcurementErrors.RuleViolation("reversal_date", "The reversal must be dated after the end of the period.");
        }

        var reversalEntry = await journal.PostReversalAsync(run, date, reason, cancellationToken).ConfigureAwait(false);
        run.Reverse(date, reason, user, context.UtcNow, reversalEntry);
        runs.Update(run);
    }
}
