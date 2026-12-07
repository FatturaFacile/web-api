// <copyright file="GrIrJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Books the ledger entries of a GR/IR closing (Laravel "GrIrPeriodClosingService"): the accrual debits the GR/IR clearing account
/// and credits the accrued liability account of the closing for the accrued total, dated the last day of the period; the reversal is
/// the storno of that entry, dated the reversal day. The accounts are the ones the closing recorded (codes of the chart of
/// accounts); a code that is not in the chart, a missing fiscal period or a lock refuses the closing with a 422 error. Both entries
/// go through <see cref="LedgerSourcePoster"/>, so the accrual is booked once per closing.
/// </summary>
/// <param name="poster">The ledger source poster.</param>
/// <param name="accounts">The chart of accounts.</param>
public sealed class GrIrJournalPoster(LedgerSourcePoster poster, IRepository<LedgerAccount> accounts) : IGrIrJournalPoster
{
    /// <inheritdoc/>
    public Task<Guid?> PostAccrualAsync(GrIrClosingRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return PostAccrualCoreAsync(run, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<Guid?> PostReversalAsync(GrIrClosingRun run, DateOnly date, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return PostReversalCoreAsync(run, date, reason, cancellationToken);
    }

    private async Task<Guid?> PostAccrualCoreAsync(GrIrClosingRun run, CancellationToken cancellationToken)
    {
        if (run.TotalAmount <= 0m)
        {
            return null;
        }

        var clearing = await RequireAsync(run.ClearingAccountCode, cancellationToken).ConfigureAwait(false);
        var accrued = await RequireAsync(run.AccruedAccountCode, cancellationToken).ConfigureAwait(false);
        var label = $"GR/IR accrual {run.PeriodKey}";
        JournalPostingLine[] lines =
        [
            new() { AccountId = clearing.Id, DebitAmount = run.TotalAmount, Currency = run.Currency, Description = label },
            new() { AccountId = accrued.Id, CreditAmount = run.TotalAmount, Currency = run.Currency, Description = label },
        ];
        var posted = await poster.PostAsync(new SourcePosting(JournalTypes.GrIrClosingSource, run.Id, run.PeriodEnd, label, lines, run.PeriodKey), cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }

    private async Task<Guid?> PostReversalCoreAsync(GrIrClosingRun run, DateOnly date, string? reason, CancellationToken cancellationToken)
    {
        var accrual = run.JournalEntryId
            ?? (await poster.FindAsync(JournalTypes.GrIrClosingSource, run.Id, cancellationToken).ConfigureAwait(false))?.Id;
        if (accrual is not { } entryId)
        {
            return null;
        }

        var reversal = await poster.ReverseAsync(entryId, date, reason, cancellationToken).ConfigureAwait(false);
        return reversal.Entry.Id;
    }

    private async Task<LedgerAccount> RequireAsync(string code, CancellationToken cancellationToken) =>
        (await accounts.ListAsync(a => a.AccountCode == code, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
        ?? throw JournalErrors.Posting($"The GR/IR account [{code}] is not in the chart of accounts of this tenant.");
}
