// <copyright file="DssLedgerReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Reads the counted statutory ledger. Sums are made in memory, as not every provider sums decimals.</summary>
/// <param name="lines">The journal lines.</param>
/// <param name="entries">The journal entries.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="rates">The exchange rates.</param>
/// <param name="master">The master data.</param>
/// <param name="executor">The query executor.</param>
public sealed class DssLedgerReader(
    IRepository<JournalLine> lines,
    IRepository<JournalEntry> entries,
    IRepository<LedgerAccount> accounts,
    IRepository<ExchangeRate> rates,
    DssMasterData master,
    IQueryExecutor executor)
{
    private static readonly HashSet<string> ContactPartners = [with(StringComparer.Ordinal), "customer", "supplier", "contact", "vendor"];

    /// <summary>Loads the context of a filter.</summary>
    /// <param name="filter">The filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The workspace.</returns>
    internal async Task<DssWorkspace> LoadAsync(DssFilter filter, CancellationToken cancellationToken)
    {
        var directory = await master.DirectoryAsync(cancellationToken).ConfigureAwait(false);
        var fx = new DssFxRates(await rates.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false));
        var facts = await FactsAsync(filter.To, filter.Currency, directory, fx, cancellationToken).ConfigureAwait(false);
        var narrowed = facts
            .Where(f => filter.IncludesEntity(f.LegalEntityId) && (filter.CostCenterIds.Count == 0 || (f.CostCenterId is { } center && filter.CostCenterIds.Contains(center))))
            .ToList();

        return new DssWorkspace(filter, directory, fx, narrowed);
    }

    /// <summary>Reads every counted line up to a day; opening balances are left out as they repeat the history.</summary>
    /// <param name="last">The last day.</param>
    /// <param name="currency">The reporting currency.</param>
    /// <param name="directory">The legal entities.</param>
    /// <param name="fx">The exchange rates.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The facts.</returns>
    internal async Task<IReadOnlyList<DssFact>> FactsAsync(DateOnly last, string currency, DssDirectory directory, DssFxRates fx, CancellationToken cancellationToken)
    {
        var query =
            from line in lines.Query()
            join entry in Counted(last) on line.JournalEntryId equals entry.Id
            join account in accounts.Query() on line.AccountId equals account.Id
            select new
            {
                line.Id,
                line.JournalEntryId,
                line.AccountId,
                account.AccountCode,
                account.AccountType,
                account.ReconciliationType,
                line.PostingDate,
                entry.CompanyId,
                entry.JournalType,
                entry.SourceDocumentType,
                line.CostCenterId,
                line.PartnerType,
                line.PartnerId,
                line.Currency,
                line.ExchangeRate,
                line.DebitAmount,
                line.CreditAmount,
                line.FunctionalDebit,
                line.FunctionalCredit,
            };
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);

        return
        [
            .. rows.Select(r =>
            {
                var legalEntity = r.CompanyId ?? directory.TenantId;
                var functionalCurrency = directory.CurrencyOf(legalEntity);
                var functional = (r.FunctionalDebit ?? (r.DebitAmount * r.ExchangeRate)) - (r.FunctionalCredit ?? (r.CreditAmount * r.ExchangeRate));
                var rate = fx.Rate(functionalCurrency, currency, r.PostingDate);
                return new DssFact
                {
                    Id = r.Id,
                    JournalEntryId = r.JournalEntryId,
                    AccountId = r.AccountId,
                    AccountCode = r.AccountCode,
                    Category = DssAccountClassifier.Classify(r.AccountCode, r.AccountType, r.ReconciliationType),
                    Date = r.PostingDate,
                    LegalEntityId = legalEntity,
                    CostCenterId = r.CostCenterId,
                    CounterpartyId = string.IsNullOrEmpty(r.PartnerType) || ContactPartners.Contains(r.PartnerType) ? r.PartnerId : null,
                    IsClosing = string.Equals(r.JournalType, JournalTypes.Closing, StringComparison.Ordinal) || string.Equals(r.SourceDocumentType, JournalTypes.YearEndClosingSource, StringComparison.Ordinal),
                    TransactionCurrency = r.Currency,
                    AmountTransaction = r.DebitAmount - r.CreditAmount,
                    FunctionalCurrency = functionalCurrency,
                    AmountFunctional = functional,
                    Amount = rate is { } value ? Math.Round(functional * value, 4, MidpointRounding.AwayFromZero) : null,
                };
            }),
        ];
    }

    /// <summary>The balance per account of the counted entries, read without the account master data.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The functional balances, debit minus credit.</returns>
    internal async Task<IReadOnlyDictionary<Guid, decimal>> AccountBalancesAsync(CancellationToken cancellationToken)
    {
        var query =
            from line in lines.Query()
            join entry in Counted(DateOnly.MaxValue) on line.JournalEntryId equals entry.Id
            select new { line.AccountId, line.ExchangeRate, line.DebitAmount, line.CreditAmount, line.FunctionalDebit, line.FunctionalCredit };
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);

        return rows
            .GroupBy(r => r.AccountId)
            .ToDictionary(g => g.Key, g => g.Sum(r => (r.FunctionalDebit ?? (r.DebitAmount * r.ExchangeRate)) - (r.FunctionalCredit ?? (r.CreditAmount * r.ExchangeRate))));
    }

    /// <summary>The number of counted journal entries.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The count.</returns>
    internal Task<int> CountEntriesAsync(CancellationToken cancellationToken) => executor.CountAsync(Counted(DateOnly.MaxValue), cancellationToken);

    /// <summary>Tells whether counted entries without a company exist.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when some exist.</returns>
    internal async Task<bool> HasUnassignedEntriesAsync(CancellationToken cancellationToken) =>
        await executor.CountAsync(Counted(DateOnly.MaxValue).Where(e => e.CompanyId == null), cancellationToken).ConfigureAwait(false) > 0;

    private IQueryable<JournalEntry> Counted(DateOnly last) =>
        entries.Query()
            .Where(e => (e.Status == JournalStatuses.Posted || e.Status == JournalStatuses.Reversed) && e.LedgerType == JournalTypes.StatutoryLedger)
            .Where(e => e.JournalType != JournalTypes.Opening && e.SourceDocumentType != JournalTypes.OpeningBalanceSource)
            .Where(e => e.PostingDate <= last);
}
