// <copyright file="ConsolidationBooksReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>
/// Reads what a consolidation is made of: the posted statutory movements of the companies (reversals net their originals, the
/// year-end closing is left out) and the intragroup balances of the period, all converted into the group currency.
/// </summary>
/// <param name="entries">The journal entries.</param>
/// <param name="journalLines">The journal lines.</param>
/// <param name="accounts">The chart of accounts.</param>
/// <param name="transactions">The intercompany operations.</param>
/// <param name="settings">The accounting settings.</param>
/// <param name="currency">The accounting currency of the tenant.</param>
/// <param name="executor">The query executor.</param>
/// <param name="scope">The company scope.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The books a consolidation reads.")]
public sealed class ConsolidationBooksReader(
    IRepository<JournalEntry> entries,
    IRepository<JournalLine> journalLines,
    IRepository<LedgerAccount> accounts,
    IRepository<CorporateIntercompanyTransaction> transactions,
    IRepository<CompanyAccountingSetting> settings,
    AccountingCurrency currency,
    IQueryExecutor executor,
    CorporateCompanyScope scope)
{
    /// <summary>Reads the movements and the intragroup balances of a run.</summary>
    /// <param name="run">The run: period, companies, group currency and rates.</param>
    /// <param name="companies">The companies of the run.</param>
    /// <param name="shares">The share of each company, from 0 to 1.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movements and the balances to remove.</returns>
    /// <exception cref="Exceptions.RequestValidationException">A rate is missing.</exception>
    public Task<(IReadOnlyList<ConsolidationPosting> Postings, IReadOnlyList<ConsolidationOffset> Offsets)> ReadAsync(
        CorporateConsolidationRun run,
        IReadOnlyDictionary<Guid, Company> companies,
        IReadOnlyDictionary<Guid, decimal> shares,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(companies);
        ArgumentNullException.ThrowIfNull(shares);
        return scope.RunAsync(companyId: null, () => ReadCoreAsync(run, companies, shares, cancellationToken));
    }

    private static decimal RateOf(CorporateConsolidationRun run, string from)
    {
        var rate = 1m;
        return string.Equals(from, run.GroupCurrency, StringComparison.Ordinal) || run.ExchangeRates.TryGetValue(from, out rate)
            ? rate
            : throw CorporateGroupErrors.RateMissing(from, run.GroupCurrency);
    }

    private static ConsolidationAccount AccountOf(LedgerAccount account) =>
        new(account.AccountCode, account.Name, account.AccountType, account.NormalBalance);

    private static void Add(
        List<ConsolidationOffset> offsets,
        string type,
        CorporateIntercompanyTransaction operation,
        Dictionary<Guid, ConsolidationAccount> chart,
        Guid? debit,
        Guid? credit,
        decimal amount,
        string label)
    {
        if (debit is { } debitId && credit is { } creditId && chart.TryGetValue(debitId, out var debitAccount) && chart.TryGetValue(creditId, out var creditAccount))
        {
            offsets.Add(new ConsolidationOffset(type, operation.Id, debitAccount, creditAccount, amount, label + operation.Reference));
        }
    }

    private async Task<(IReadOnlyList<ConsolidationPosting> Postings, IReadOnlyList<ConsolidationOffset> Offsets)> ReadCoreAsync(
        CorporateConsolidationRun run,
        IReadOnlyDictionary<Guid, Company> companies,
        IReadOnlyDictionary<Guid, decimal> shares,
        CancellationToken cancellationToken)
    {
        var ids = companies.Keys.ToList();
        var (from, to) = (run.PeriodStart, run.PeriodEnd);
        var posted = entries.Query()
            .Where(e => (e.Status == JournalStatuses.Posted || e.Status == JournalStatuses.Reversed) && e.LedgerType == JournalTypes.StatutoryLedger)
            .Where(e => e.JournalType != JournalTypes.Closing && e.SourceDocumentType != JournalTypes.YearEndClosingSource)
            .Where(e => e.PostingDate >= from && e.PostingDate <= to && e.CompanyId != null && ids.Contains(e.CompanyId.Value));
        var movements = await executor.ToListAsync(
            from line in journalLines.Query()
            join entry in posted on line.JournalEntryId equals entry.Id
            select new
            {
                CompanyId = entry.CompanyId!.Value,
                line.AccountId,
                line.Currency,
                line.DebitAmount,
                line.CreditAmount,
                line.FunctionalDebit,
                line.FunctionalCredit,
            },
            cancellationToken).ConfigureAwait(false);

        var operations = await transactions.ListAsync(
            t => ids.Contains(t.SellerCompanyId) && ids.Contains(t.BuyerCompanyId) && t.TransactionDate >= from && t.TransactionDate <= to,
            cancellationToken).ConfigureAwait(false);

        // An operation cancelled after the period still has its balances in the books of the period.
        operations = [.. operations.Where(t => t.CancelledOn is not { } cancelled || cancelled > to).OrderBy(t => t.TransactionDate).ThenBy(t => t.Id)];
        var accountSettings = (await settings.ListAsync(s => ids.Contains(s.CompanyId), cancellationToken).ConfigureAwait(false))
            .ToDictionary(s => s.CompanyId);
        var accountIds = movements.Select(m => m.AccountId)
            .Concat(accountSettings.Values.SelectMany(s => new[] { s.IcReceivableAccountId, s.IcPayableAccountId, s.IcRevenueAccountId, s.IcExpenseAccountId }).OfType<Guid>())
            .Distinct()
            .ToList();
        var chart = (await accounts.ListAsync(a => accountIds.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id, AccountOf);
        var accounting = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);

        var postings = new List<ConsolidationPosting>();
        foreach (var movement in movements)
        {
            if (!chart.TryGetValue(movement.AccountId, out var account))
            {
                continue;
            }

            // A line in the currency of the company is converted from it; any other line from its accounting currency value.
            var own = companies[movement.CompanyId].Currency;
            var inOwn = string.Equals(movement.Currency, own, StringComparison.Ordinal);
            var rate = RateOf(run, inOwn ? own : accounting);
            postings.Add(new ConsolidationPosting(
                movement.CompanyId,
                account,
                (inOwn ? movement.DebitAmount : movement.FunctionalDebit ?? movement.DebitAmount) * rate,
                (inOwn ? movement.CreditAmount : movement.FunctionalCredit ?? movement.CreditAmount) * rate));
        }

        var offsets = new List<ConsolidationOffset>();
        foreach (var operation in operations)
        {
            if (!accountSettings.TryGetValue(operation.SellerCompanyId, out var seller) || !accountSettings.TryGetValue(operation.BuyerCompanyId, out var buyer))
            {
                continue;
            }

            // Both sides are removed at the smaller of their factors, so a partly consolidated company leaves no negative balance.
            var factor = Math.Min(
                shares[operation.SellerCompanyId] * RateOf(run, companies[operation.SellerCompanyId].Currency),
                shares[operation.BuyerCompanyId] * RateOf(run, companies[operation.BuyerCompanyId].Currency));
            Add(offsets, CorporateIntercompanyVocabulary.ReceivablePayable, operation, chart, buyer.IcPayableAccountId, seller.IcReceivableAccountId, operation.GrossAmount * factor, "IC balance ");
            Add(offsets, CorporateIntercompanyVocabulary.RevenueExpense, operation, chart, seller.IcRevenueAccountId, buyer.IcExpenseAccountId, operation.NetAmount * factor, "IC result ");
        }

        return (postings, offsets);
    }

}
