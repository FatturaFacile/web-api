// <copyright file="RemittanceLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Books the presentation, the settlement and the returns of the remittances (Laravel "CollectionLedgerPoster").</summary>
/// <param name="defaults">The control and default accounts.</param>
/// <param name="poster">The journal poster.</param>
/// <param name="accounts">The bank accounts.</param>
public sealed class RemittanceLedger(LedgerDefaultAccounts defaults, LedgerSourcePoster poster, IRepository<BankAccount> accounts)
{
    private static readonly (string Code, string Name, string Type, string Balance) PortfolioAfter = ("1250", "Bills for collection after payment (Effetti al dopo incasso)", LedgerAccountTypes.Asset, NormalBalances.Debit);
    private static readonly (string Code, string Name, string Type, string Balance) PortfolioSbf = ("1260", "Bills subject to collection (Effetti SBF)", LedgerAccountTypes.Asset, NormalBalances.Debit);
    private static readonly (string Code, string Name, string Type, string Balance) Assigned = ("1270", "Receivables assigned with recourse (Crediti ceduti pro solvendo)", LedgerAccountTypes.Asset, NormalBalances.Debit);
    private static readonly (string Code, string Name, string Type, string Balance) FactorReceivable = ("1280", "Receivables from the factor (Crediti vs factor)", LedgerAccountTypes.Asset, NormalBalances.Debit);
    private static readonly (string Code, string Name, string Type, string Balance) SbfDebt = ("2250", "Bank SBF advances (Banca c/anticipi SBF)", LedgerAccountTypes.Liability, NormalBalances.Credit);
    private static readonly (string Code, string Name, string Type, string Balance) FactorDebt = ("2260", "Factor advances (Debiti vs factor)", LedgerAccountTypes.Liability, NormalBalances.Credit);
    private static readonly (string Code, string Name, string Type, string Balance) UnpaidCharges = ("6510", "Unpaid bank charges (Oneri insoluti)", LedgerAccountTypes.Expense, NormalBalances.Debit);
    private static readonly (string Code, string Name, string Type, string Balance) Commissions = ("6520", "Collection commissions (Commissioni su incassi)", LedgerAccountTypes.Expense, NormalBalances.Debit);
    private static readonly (string Code, string Name, string Type, string Balance) InterestExpense = ("6530", "Interest on advances (Interessi passivi su anticipi)", LedgerAccountTypes.Expense, NormalBalances.Debit);
    private static readonly (string Code, string Name, string Type, string Balance) FactoringCosts = ("6540", "Factoring costs (Costi di factoring)", LedgerAccountTypes.Expense, NormalBalances.Debit);

    /// <summary>Books the presentation of a remittance.</summary>
    /// <param name="batch">The remittance.</param>
    /// <param name="items">Its receivables.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The data does not allow the operation.</exception>
    public Task<Guid> PresentationAsync(CollectionRemittanceBatch batch, IReadOnlyList<CollectionRemittanceItem> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(batch);
        ArgumentNullException.ThrowIfNull(items);
        return PresentationAsyncCoreAsync(batch, items, cancellationToken);
    }

    /// <summary>Books the maturity of receivables.</summary>
    /// <param name="batch">The remittance.</param>
    /// <param name="items">The matured receivables.</param>
    /// <param name="interest">The interest on their advances.</param>
    /// <param name="date">The booking day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry.</returns>
    public Task<Guid> SettlementAsync(CollectionRemittanceBatch batch, IReadOnlyList<CollectionRemittanceItem> items, decimal interest, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(batch);
        ArgumentNullException.ThrowIfNull(items);
        return SettlementAsyncCoreAsync(batch, items, interest, date, cancellationToken);
    }

    /// <summary>Books a receivable that comes back, recalled or unpaid.</summary>
    /// <param name="batch">The remittance.</param>
    /// <param name="item">The receivable.</param>
    /// <param name="charges">The charges of the bank.</param>
    /// <param name="date">The booking day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The data does not allow the operation.</exception>
    public Task<Guid> ReturnAsync(CollectionRemittanceBatch batch, CollectionRemittanceItem item, decimal charges, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(batch);
        ArgumentNullException.ThrowIfNull(item);
        return ReturnAsyncCoreAsync(batch, item, charges, date, cancellationToken);
    }

    private static ((string Code, string Name, string Type, string Balance) Portfolio, (string Code, string Name, string Type, string Balance)? Debt) Accounts(string mode) => mode switch
    {
        AccountingModes.SubjectToCollection => (PortfolioSbf, SbfDebt),
        AccountingModes.ProSolvendo => (Assigned, FactorDebt),
        _ => (PortfolioAfter, null),
    };

    private static JournalPostingLine Debit(Guid account, decimal amount, string description) => new() { AccountId = account, DebitAmount = amount, Description = description };

    private static JournalPostingLine Credit(Guid account, decimal amount, string description) => new() { AccountId = account, CreditAmount = amount, Description = description };

    private Task<Guid> AccountAsync((string Code, string Name, string Type, string Balance) account, CancellationToken cancellationToken) =>
        defaults.ByCodeAsync(account.Code, account.Name, account.Type, account.Balance, cancellationToken);

    private async Task ReceivablesAsync(List<JournalPostingLine> lines, IReadOnlyList<CollectionRemittanceItem> items, bool debit, string description, CancellationToken cancellationToken)
    {
        var account = await defaults.ReceivablesAsync(cancellationToken).ConfigureAwait(false);
        foreach (var group in items.GroupBy(i => i.CustomerId))
        {
            var amount = group.Sum(i => i.Amount);
            lines.Add((debit ? Debit(account, amount, description) : Credit(account, amount, description)) with { PartnerType = "customer", PartnerId = group.Key });
        }
    }

    private async Task<Guid> BankAsync(CollectionRemittanceBatch batch, CancellationToken cancellationToken)
    {
        var bank = await accounts.GetByIdAsync(batch.CompanyBankAccountId, cancellationToken).ConfigureAwait(false);
        return bank?.GlAccountId ?? await defaults.BankAsync(batch.Currency, bank?.Iban, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid> PostAsync(CollectionRemittanceBatch batch, (string SourceType, Guid SourceId, string Prefix, string Step) source, DateOnly date, List<JournalPostingLine> lines, CancellationToken cancellationToken)
    {
        var (sourceType, sourceId, prefix, step) = source;
        var description = string.Create(CultureInfo.InvariantCulture, $"Collection remittance no. {batch.BatchNumber}: {step}");
        var posted = await poster.PostAsync(
            new SourcePosting(sourceType, sourceId, date, description, [.. lines.Where(l => l.DebitAmount > 0m || l.CreditAmount > 0m)], EntryNumber: SourcePosting.NewEntryNumber("COL-" + prefix)),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }

    private async Task<Guid> PresentationAsyncCoreAsync(CollectionRemittanceBatch batch, IReadOnlyList<CollectionRemittanceItem> items, CancellationToken cancellationToken)
    {
        var bank = await BankAsync(batch, cancellationToken).ConfigureAwait(false);
        var total = batch.TotalAmount;
        var advance = batch.AdvanceAmount;
        List<JournalPostingLine> lines = [];
        if (string.Equals(batch.AccountingMode, AccountingModes.ProSoluto, StringComparison.Ordinal))
        {
            var costs = batch.AccruedInterestEstimate + batch.CommissionAmount;
            var residual = total - advance - costs;
            if (residual < 0m)
            {
                throw Common.CollectionErrors.CostsExceedResidual();
            }

            await ReceivablesAsync(lines, items, debit: false, "Assignment without recourse", cancellationToken).ConfigureAwait(false);
            lines.Add(Debit(bank, advance, "Factor advance"));
            lines.Add(Debit(await AccountAsync(FactoringCosts, cancellationToken).ConfigureAwait(false), costs, "Factoring commission and interest"));
            lines.Add(Debit(await AccountAsync(FactorReceivable, cancellationToken).ConfigureAwait(false), residual, "Residual due by the factor"));
        }
        else
        {
            var (portfolio, debt) = Accounts(batch.AccountingMode);
            lines.Add(Debit(await AccountAsync(portfolio, cancellationToken).ConfigureAwait(false), total, "Receivables remitted"));
            await ReceivablesAsync(lines, items, debit: false, "Receivables remitted", cancellationToken).ConfigureAwait(false);
            if (debt is { } owed)
            {
                lines.Add(Debit(bank, advance, "Advance credited"));
                lines.Add(Credit(await AccountAsync(owed, cancellationToken).ConfigureAwait(false), advance, "Advance received"));
            }

            if (batch.CommissionAmount > 0m)
            {
                lines.Add(Debit(await AccountAsync(Commissions, cancellationToken).ConfigureAwait(false), batch.CommissionAmount, "Presentation commission"));
                lines.Add(Credit(bank, batch.CommissionAmount, "Presentation commission"));
            }
        }

        return await PostAsync(batch, ("collection_remittance", batch.Id, "PRE", "presentation"), batch.RemittanceDate, lines, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid> SettlementAsyncCoreAsync(CollectionRemittanceBatch batch, IReadOnlyList<CollectionRemittanceItem> items, decimal interest, DateOnly date, CancellationToken cancellationToken)
    {
        var bank = await BankAsync(batch, cancellationToken).ConfigureAwait(false);
        var total = items.Sum(i => i.Amount);
        var advance = items.Sum(i => i.AdvanceAmount);
        List<JournalPostingLine> lines = [];
        if (string.Equals(batch.AccountingMode, AccountingModes.ProSoluto, StringComparison.Ordinal))
        {
            var residual = total - advance - items.Sum(i => i.FeeAmount);
            lines.Add(Debit(bank, residual, "Balance paid by the factor"));
            lines.Add(Credit(await AccountAsync(FactorReceivable, cancellationToken).ConfigureAwait(false), residual, "Balance paid by the factor"));
        }
        else
        {
            var (portfolio, debt) = Accounts(batch.AccountingMode);
            if (debt is { } owed)
            {
                lines.Add(Debit(await AccountAsync(owed, cancellationToken).ConfigureAwait(false), advance, "Advance closed"));
                lines.Add(Debit(bank, total - advance, "Balance collected"));
            }
            else
            {
                lines.Add(Debit(bank, total, "Receivables collected"));
            }

            lines.Add(Credit(await AccountAsync(portfolio, cancellationToken).ConfigureAwait(false), total, "Receivables collected"));
            if (interest > 0m)
            {
                lines.Add(Debit(await AccountAsync(InterestExpense, cancellationToken).ConfigureAwait(false), interest, "Interest on the advances"));
                lines.Add(Credit(bank, interest, "Interest on the advances"));
            }
        }

        // Every receivable matures once, so the first one of the group identifies the entry.
        return await PostAsync(batch, ("collection_remittance_settlement", items[0].Id, "SET", "maturity"), date, lines, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid> ReturnAsyncCoreAsync(CollectionRemittanceBatch batch, CollectionRemittanceItem item, decimal charges, DateOnly date, CancellationToken cancellationToken)
    {
        if (string.Equals(batch.AccountingMode, AccountingModes.ProSoluto, StringComparison.Ordinal))
        {
            throw Common.CollectionErrors.NoRecourse();
        }

        var bank = await BankAsync(batch, cancellationToken).ConfigureAwait(false);
        List<JournalPostingLine> lines = [];
        await ReceivablesAsync(lines, [item], debit: true, "Receivable reopened", cancellationToken).ConfigureAwait(false);
        if (string.Equals(item.Status, CollectionItemStatuses.Collected, StringComparison.Ordinal))
        {
            // The transitory accounts are already closed: the bank takes the money back.
            lines.Add(Credit(bank, item.Amount, "Refund after maturity"));
        }
        else
        {
            var (portfolio, debt) = Accounts(batch.AccountingMode);
            lines.Add(Credit(await AccountAsync(portfolio, cancellationToken).ConfigureAwait(false), item.Amount, "Receivable returned"));
            if (debt is { } owed)
            {
                lines.Add(Debit(await AccountAsync(owed, cancellationToken).ConfigureAwait(false), item.AdvanceAmount, "Advance reversed"));
                lines.Add(Credit(bank, item.AdvanceAmount, "Advance taken back"));
            }
        }

        if (charges > 0m)
        {
            lines.Add(Debit(await AccountAsync(UnpaidCharges, cancellationToken).ConfigureAwait(false), charges, "Unpaid charges"));
            lines.Add(Credit(bank, charges, "Unpaid charges"));
        }

        return await PostAsync(batch, ("collection_remittance_return", item.Id, "UNP", "return"), date, lines, cancellationToken).ConfigureAwait(false);
    }
}
