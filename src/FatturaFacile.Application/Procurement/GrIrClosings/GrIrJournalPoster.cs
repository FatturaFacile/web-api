// <copyright file="GrIrJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Books the GR/IR accrual of a closed period and its reversal (Laravel "GrIrPeriodClosingService::postAccrual"): the accrual
/// debits the clearing account and credits the accrued account of the closing (both created as liabilities when the chart lacks
/// them), dated the last day of the period; the reversal is the storno entry of the accrual. The entries go through
/// <see cref="LedgerSourcePoster"/>, so a closing is booked once; a missing fiscal period or lock refuses it with a 422 error.
/// </summary>
/// <param name="poster">The ledger source poster.</param>
/// <param name="accounts">The accounts, created on first use.</param>
/// <param name="mapping">The names of the accounts of the accounting standard.</param>
public sealed class GrIrJournalPoster(LedgerSourcePoster poster, LedgerDefaultAccounts accounts, GrIrAccountMappingResolver mapping) : IGrIrJournalPoster
{
    private const string EntryPrefix = "GRIR-ACC-";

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

        var set = await mapping.ResolveAsync(run.TenantId ?? Guid.Empty, cancellationToken).ConfigureAwait(false);
        var clearing = await accounts.LiabilityAsync(run.ClearingAccountCode, set.ClearingAccountName, cancellationToken).ConfigureAwait(false);
        var accrued = await accounts.LiabilityAsync(run.AccruedAccountCode, set.AccruedAccountName, cancellationToken).ConfigureAwait(false);
        var day = run.PeriodEnd.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        JournalPostingLine[] lines =
        [
            new() { AccountId = clearing, DebitAmount = run.TotalAmount, Currency = run.Currency, Description = $"GR/IR clearing moved to {run.AccruedAccountCode}" },
            new() { AccountId = accrued, CreditAmount = run.TotalAmount, Currency = run.Currency, Description = $"Goods received not invoiced at {day}" },
        ];
        var posted = await poster.PostAsync(
            new SourcePosting(
                JournalTypes.GrIrClosingSource,
                run.Id,
                run.PeriodEnd,
                $"GR/IR accrual (goods received not invoiced) {run.PeriodKey}",
                lines,
                run.PeriodKey,
                EntryPrefix + run.PeriodKey),
            cancellationToken).ConfigureAwait(false);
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

        var reversal = await poster.ReverseAsync(entryId, date, reason ?? $"GR/IR accrual {run.PeriodKey}", cancellationToken).ConfigureAwait(false);
        return reversal.Entry.Id;
    }
}
