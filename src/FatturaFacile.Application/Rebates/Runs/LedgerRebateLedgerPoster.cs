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
    public Task<Guid> PostSetOffAsync(RebateSettlement settlement, RebateAgreement agreement, DateOnly date, Guid payablesAccountId, Guid? vatAccountId, string description, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settlement);
        ArgumentNullException.ThrowIfNull(agreement);
        return PostSetOffCoreAsync(settlement, agreement, date, payablesAccountId, vatAccountId, description, cancellationToken);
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

    private async Task<Guid> PostSetOffCoreAsync(RebateSettlement settlement, RebateAgreement agreement, DateOnly date, Guid payablesAccountId, Guid? vatAccountId, string description, CancellationToken cancellationToken)
    {
        var tax = settlement.TaxAmount ?? 0m;
        List<JournalPostingLine> lines =
        [
            new() { AccountId = payablesAccountId, DebitAmount = settlement.Amount + tax, CreditAmount = 0m, Currency = agreement.Currency, Description = "Supplier payable set off" },
            new() { AccountId = agreement.AccrualAccountId!.Value, DebitAmount = 0m, CreditAmount = settlement.Amount, Currency = agreement.Currency, Description = "Accrued supplier rebate settled" },
        ];
        if (tax > 0m)
        {
            lines.Add(new() { AccountId = vatAccountId!.Value, DebitAmount = 0m, CreditAmount = tax, Currency = agreement.Currency, Description = "VAT on supplier rebate" });
        }

        var posted = await poster.PostAsync(
            new SourcePosting(JournalTypes.RebateSetOffSource, settlement.Id, date, description, lines, agreement.Code, SourcePosting.NewEntryNumber("REBATE")),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }

    private async Task<Guid> ReverseCoreAsync(Guid journalEntryId, DateOnly date, string reason, CancellationToken cancellationToken)
    {
        var reversed = await poster.ReverseAsync(journalEntryId, date, reason, cancellationToken).ConfigureAwait(false);
        return reversed.Entry.Id;
    }
}
