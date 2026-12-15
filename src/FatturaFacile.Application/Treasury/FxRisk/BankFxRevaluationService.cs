// <copyright file="BankFxRevaluationService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.FxRisk;

/// <summary>
/// Revalues a foreign currency bank account (Laravel "BankFxRevaluationService"): the foreign balance of its ledger account at the closing
/// rate against its book value. The difference is posted as an unrealised gain or loss, once per account and period end.
/// </summary>
/// <param name="revaluations">The revaluations.</param>
/// <param name="rates">The exchange rates.</param>
/// <param name="entries">The journal entries.</param>
/// <param name="journalLines">The journal lines.</param>
/// <param name="ledgerAccounts">The ledger accounts of the treasury.</param>
/// <param name="poster">The ledger poster.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BankFxRevaluationService(
    IRepository<BankFxRevaluation> revaluations,
    IRepository<ExchangeRate> rates,
    IRepository<JournalEntry> entries,
    IRepository<JournalLine> journalLines,
    TreasuryLedgerAccounts ledgerAccounts,
    LedgerSourcePoster poster,
    IUnitOfWork unitOfWork)
{
    /// <summary>The preference naming the account of the unrealised gains.</summary>
    public const string GainSetting = "fx_unrealised_gain_account_code";

    /// <summary>The preference naming the account of the unrealised losses.</summary>
    public const string LossSetting = "fx_unrealised_loss_account_code";

    private const string Field = "period_end_date";

    /// <summary>Revalues an account at a period end; a repeated call returns the revaluation already stored.</summary>
    /// <param name="account">The account.</param>
    /// <param name="date">The period end.</param>
    /// <param name="baseCurrency">The accounting currency.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revaluation.</returns>
    public Task<BankFxRevaluation> RevalueAsync(BankAccount account, DateOnly date, string baseCurrency, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);
        ArgumentException.ThrowIfNullOrWhiteSpace(baseCurrency);
        return RevalueCoreAsync(account, date, baseCurrency, cancellationToken);
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static JournalPostingLine Line(Guid account, decimal debit, decimal credit, string description, string currency) =>
        new() { AccountId = account, DebitAmount = debit, CreditAmount = credit, Currency = currency, Description = description };

    private static decimal Functional(JournalLine line, string baseCurrency)
    {
        if (line.FunctionalDebit is not null || line.FunctionalCredit is not null)
        {
            return (line.FunctionalDebit ?? 0m) - (line.FunctionalCredit ?? 0m);
        }

        var isDebit = line.DebitAmount > 0m;
        var booked = isDebit ? line.DebitAmount : line.CreditAmount;
        var amount = string.Equals(line.Currency, baseCurrency, StringComparison.Ordinal) ? booked : line.AmountInFunctionalCurrency;
        return isDebit ? amount : -amount;
    }

    private async Task<BankFxRevaluation> RevalueCoreAsync(BankAccount account, DateOnly date, string baseCurrency, CancellationToken cancellationToken)
    {
        var existing = await revaluations.ListAsync(r => r.BankAccountId == account.Id && r.PeriodEndDate == date, cancellationToken).ConfigureAwait(false);
        if (existing.Count > 0)
        {
            return existing[0];
        }

        var bank = TreasuryLedgerAccounts.BankOf(account, "bank_account_id");
        var rate = await ClosingRateAsync(baseCurrency, account.Currency, date, cancellationToken).ConfigureAwait(false);
        var (foreign, book) = await BalancesAsync(bank, account.Currency, baseCurrency, date, cancellationToken).ConfigureAwait(false);
        var revaluation = new BankFxRevaluation(account.Id, date, account.Currency);
        revaluation.Value(rate, foreign, book, Round(foreign / rate));
        revaluation.EnsureIdentity();
        await revaluations.AddAsync(revaluation, cancellationToken).ConfigureAwait(false);
        if (revaluation.UnrealizedGainLoss != 0m)
        {
            await PostAsync(revaluation, account, bank, baseCurrency, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return revaluation;
    }

    private async Task PostAsync(BankFxRevaluation revaluation, BankAccount account, Guid bank, string baseCurrency, CancellationToken cancellationToken)
    {
        var isGain = revaluation.UnrealizedGainLoss > 0m;
        var counter = await ledgerAccounts.ConfiguredAsync(isGain ? GainSetting : LossSetting, Field, cancellationToken).ConfigureAwait(false);
        var amount = Math.Abs(revaluation.UnrealizedGainLoss);
        var day = revaluation.PeriodEndDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var label = $"FX revaluation {account.Currency} {account.Iban} at {day} (rate {revaluation.ClosingRate.ToString("0.######", CultureInfo.InvariantCulture)})";
        var debit = isGain ? bank : counter;
        var credit = isGain ? counter : bank;
        var posted = await poster.PostAsync(
            new SourcePosting(
                JournalTypes.TreasuryFxRevaluationSource,
                revaluation.Id,
                revaluation.PeriodEndDate,
                label,
                [Line(debit, amount, 0m, label, baseCurrency), Line(credit, 0m, amount, label, baseCurrency)],
                EntryNumber: SourcePosting.NewEntryNumber("FXR")),
            cancellationToken).ConfigureAwait(false);
        revaluation.LinkJournal(posted.Entry.Id);
    }

    private async Task<decimal> ClosingRateAsync(string baseCurrency, string currency, DateOnly date, CancellationToken cancellationToken)
    {
        var known = (await rates.ListAsync(r => r.Source == baseCurrency && r.Target == currency && r.EffectiveDate <= date, cancellationToken).ConfigureAwait(false)).Where(r => r.IsReferenceRate).ToList();
        return known.OrderByDescending(r => r.EffectiveDate).FirstOrDefault()?.Rate
            ?? throw new FieldRuleViolationException(
                "treasury_fx_rate_missing",
                Field,
                $"No {baseCurrency}/{currency} exchange rate on or before the period end: synchronise the exchange rates first.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["base"] = baseCurrency, ["currency"] = currency });
    }

    private async Task<(decimal Foreign, decimal Book)> BalancesAsync(Guid bank, string currency, string baseCurrency, DateOnly date, CancellationToken cancellationToken)
    {
        var lines = await journalLines.ListAsync(l => l.AccountId == bank && l.PostingDate <= date, cancellationToken).ConfigureAwait(false);
        var entryIds = lines.Select(l => l.JournalEntryId).Distinct().ToList();
        var booked = (await entries.ListAsync(
                e => entryIds.Contains(e.Id) && (e.Status == JournalStatuses.Posted || e.Status == JournalStatuses.Reversed),
                cancellationToken).ConfigureAwait(false))
            .Select(e => e.Id)
            .ToHashSet();
        var foreign = 0m;
        var book = 0m;
        foreach (var line in lines.Where(l => booked.Contains(l.JournalEntryId)))
        {
            if (string.Equals(line.Currency, currency, StringComparison.Ordinal))
            {
                foreign += line.DebitAmount - line.CreditAmount;
            }

            book += Functional(line, baseCurrency);
        }

        return (Round(foreign), Round(book));
    }

}
