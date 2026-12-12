// <copyright file="LedgerRebateLedgerPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Rebates;

namespace FatturaFacile.Application.Rebates.Runs;

/// <summary>
/// Books the rebate entries through the source poster of the general ledger (Laravel "RebateLedgerPoster").
/// </summary>
/// <param name="poster">The source poster.</param>
public sealed class LedgerRebateLedgerPoster(LedgerSourcePoster poster) : IRebateLedgerPoster
{
    /// <inheritdoc/>
    public Task<Guid> PostAccrualAsync(RebateAccrualRun run, RebateAgreement agreement, decimal amount, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(agreement);
        return PostAccrualCoreAsync(run, agreement, amount, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<Guid> ReverseAsync(Guid journalEntryId, DateOnly date, string reason, CancellationToken cancellationToken) =>
        ReverseCoreAsync(journalEntryId, date, reason, cancellationToken);

    private async Task<Guid> PostAccrualCoreAsync(RebateAccrualRun run, RebateAgreement agreement, decimal amount, CancellationToken cancellationToken)
    {
        var debitAccrued = amount >= 0m;
        var value = Math.Abs(amount);
        JournalPostingLine[] lines =
        [
            new() { AccountId = agreement.AccrualAccountId!.Value, DebitAmount = debitAccrued ? value : 0m, CreditAmount = debitAccrued ? 0m : value, Currency = agreement.Currency, Description = "Accrued supplier rebate" },
            new() { AccountId = agreement.IncomeAccountId!.Value, DebitAmount = debitAccrued ? 0m : value, CreditAmount = debitAccrued ? value : 0m, Currency = agreement.Currency, Description = "Supplier rebate income" },
        ];
        var description = string.Create(CultureInfo.InvariantCulture, $"Rebate {agreement.Code} accrued to {run.PeriodEnd:yyyy-MM-dd}");
        var posted = await poster.PostAsync(
            new SourcePosting(JournalTypes.RebateAccrualSource, run.Id, run.PeriodEnd, description, lines, agreement.Code, SourcePosting.NewEntryNumber("REBATE")),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }

    private async Task<Guid> ReverseCoreAsync(Guid journalEntryId, DateOnly date, string reason, CancellationToken cancellationToken)
    {
        var reversed = await poster.ReverseAsync(journalEntryId, date, reason, cancellationToken).ConfigureAwait(false);
        return reversed.Entry.Id;
    }
}
