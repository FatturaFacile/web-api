// <copyright file="ControlAccountReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Reconciliations;

/// <summary>
/// Reads the figures a control account is reconciled with, in the accounting currency of the tenant (Laravel
/// "AccountingReconciliationService" and "FunctionalAmount"): the ledger side at the functional amounts of its posted lines, the open
/// items at the historical rate of the line that opened them.
/// </summary>
/// <param name="lines">The journal line repository.</param>
/// <param name="entries">The journal repository.</param>
/// <param name="customerItems">The customer subledger items.</param>
/// <param name="supplierItems">The supplier subledger items.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="executor">The query executor.</param>
public sealed class ControlAccountReader(
    IRepository<JournalLine> lines,
    IRepository<JournalEntry> entries,
    IRepository<CustomerSubledgerItem> customerItems,
    IRepository<SupplierSubledgerItem> supplierItems,
    AccountingCurrency currency,
    IQueryExecutor executor)
{
    private static readonly string[] OpenStatuses = [SubledgerStatuses.Open, SubledgerStatuses.Partial];

    /// <summary>
    /// Sums the debit and the credit of the posted lines of an account in the accounting currency.
    /// </summary>
    /// <param name="accountId">The account.</param>
    /// <param name="withoutFxRevaluations">Whether to leave out the period-end exchange revaluations of the open items: they adjust the account without opening an item, so they never match the subledger.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The debit and the credit.</returns>
    public async Task<(decimal Debit, decimal Credit)> PostedBalanceAsync(Guid accountId, bool withoutFxRevaluations, CancellationToken cancellationToken)
    {
        var query = from line in lines.Query()
                    join entry in entries.Query() on line.JournalEntryId equals entry.Id
                    where line.AccountId == accountId && entry.Status == JournalStatuses.Posted
                    select new Posting(entry.SourceDocumentType, line.FunctionalDebit, line.DebitAmount, line.FunctionalCredit, line.CreditAmount);
        var postings = (await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false))
            .Where(p => !withoutFxRevaluations || !string.Equals(p.Source, JournalTypes.FxRevaluationSource, StringComparison.Ordinal))
            .ToList();
        return (postings.Sum(p => p.FunctionalDebit ?? p.Debit), postings.Sum(p => p.FunctionalCredit ?? p.Credit));
    }

    /// <summary>
    /// Sums the open customer items in the accounting currency.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open amount of the customer items.</returns>
    public async Task<decimal> OpenCustomerItemsAsync(CancellationToken cancellationToken)
    {
        var items = await customerItems.ListAsync(i => OpenStatuses.Contains(i.Status), cancellationToken).ConfigureAwait(false);
        return await SumOpenAsync([.. items.Select(i => new OpenItem(i.JournalEntryId, i.CustomerId, i.Currency, i.OpenAmount))], cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Sums the open supplier items in the accounting currency.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open amount of the supplier items.</returns>
    public async Task<decimal> OpenSupplierItemsAsync(CancellationToken cancellationToken)
    {
        var items = await supplierItems.ListAsync(i => OpenStatuses.Contains(i.Status), cancellationToken).ConfigureAwait(false);
        return await SumOpenAsync([.. items.Select(i => new OpenItem(i.JournalEntryId, i.SupplierId, i.Currency, i.OpenAmount))], cancellationToken).ConfigureAwait(false);
    }

    private async Task<decimal> SumOpenAsync(List<OpenItem> items, CancellationToken cancellationToken)
    {
        var accounting = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        var entryIds = items.Select(i => i.EntryId).Distinct().ToList();
        var opening = (await lines.ListAsync(l => entryIds.Contains(l.JournalEntryId), cancellationToken).ConfigureAwait(false)).ToLookup(l => l.JournalEntryId);
        var total = 0m;
        foreach (var item in items)
        {
            var opened = opening[item.EntryId].Where(l => l.PartnerId == item.PartnerId).OrderBy(l => l.LineNumber).FirstOrDefault();
            var rate = opened?.ExchangeRate ?? 1m;
            total += string.Equals(item.Currency, accounting, StringComparison.OrdinalIgnoreCase)
                ? item.OpenAmount
                : decimal.Round(item.OpenAmount * rate, JournalLine.AmountDecimals, MidpointRounding.AwayFromZero);
        }

        return total;
    }

    private sealed record Posting(string? Source, decimal? FunctionalDebit, decimal Debit, decimal? FunctionalCredit, decimal Credit);

    private sealed record OpenItem(Guid EntryId, Guid PartnerId, string Currency, decimal OpenAmount);
}
