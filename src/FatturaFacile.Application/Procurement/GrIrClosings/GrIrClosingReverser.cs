// <copyright file="GrIrClosingReverser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Reverses the accrual of a GR/IR closing (Laravel "GrIrPeriodClosingService::reverse"), by default on its reversal date (the
/// first day of the next period). The general ledger is not ported: the reversal is a state change and no journal entry is
/// posted.
/// </summary>
/// <param name="runs">The closings.</param>
/// <param name="context">The clock of the tenant.</param>
public sealed class GrIrClosingReverser(IRepository<GrIrClosingRun> runs, FulfilmentContext context)
{
    /// <summary>
    /// Reverses the accrual; the changes are saved by the caller.
    /// </summary>
    /// <param name="run">The tracked closing.</param>
    /// <param name="reason">The reason, or <see langword="null"/>.</param>
    /// <param name="reversalDate">The day of the reversal, or <see langword="null"/> for the planned one.</param>
    /// <param name="user">The user who reverses it, or <see langword="null"/> for the automatic reversal.</param>
    /// <exception cref="Exceptions.RequestValidationException">The closing has no accrual to reverse, was already reversed or the date is not after the period end (422).</exception>
    public void Reverse(GrIrClosingRun run, string? reason, DateOnly? reversalDate, Guid? user)
    {
        ArgumentNullException.ThrowIfNull(run);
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

        run.Reverse(date, reason, user, context.UtcNow);
        runs.Update(run);
    }

    /// <summary>
    /// Reverses the accrual when its date has come; a closing that is not pending or not due is left as it is.
    /// </summary>
    /// <param name="run">The tracked closing.</param>
    /// <param name="today">The current day of the tenant.</param>
    /// <param name="user">The user who triggered it.</param>
    public void ReverseWhenDue(GrIrClosingRun run, DateOnly today, Guid? user)
    {
        ArgumentNullException.ThrowIfNull(run);
        if (!string.Equals(run.ReversalStatus, GrIrClosingStatuses.ReversalPending, StringComparison.Ordinal) || run.ReversalDate > today)
        {
            return;
        }

        Reverse(run, reason: null, reversalDate: null, user: user);
    }
}
