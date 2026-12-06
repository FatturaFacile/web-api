// <copyright file="FxOpenItemReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.FxRevaluations;

/// <summary>
/// Reads the open receivables and payables in a foreign currency and groups them by side, currency and control account, with their book
/// value at the historical rate of the line that opened each item (Laravel "OpenItemFxRevaluationService::revalue", first half).
/// </summary>
/// <param name="customerItems">The customer subledger items.</param>
/// <param name="supplierItems">The supplier subledger items.</param>
/// <param name="lines">The journal line repository.</param>
public sealed class FxOpenItemReader(IRepository<CustomerSubledgerItem> customerItems, IRepository<SupplierSubledgerItem> supplierItems, IRepository<JournalLine> lines)
{
    private static readonly string[] OpenStatuses = [SubledgerStatuses.Open, SubledgerStatuses.Partial];

    /// <summary>
    /// Reads the groups of the items opened on or before a date, receivables first.
    /// </summary>
    /// <param name="accountingCurrency">The accounting currency; items in it are not revalued.</param>
    /// <param name="date">The date of the revaluation.</param>
    /// <param name="currency">The only currency to revalue, when stated.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The groups, in order of discovery.</returns>
    public Task<IReadOnlyList<FxOpenItemGroup>> ReadGroupsAsync(string accountingCurrency, DateOnly date, string? currency, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(accountingCurrency);
        return ReadGroupsCoreAsync(accountingCurrency, date, currency, cancellationToken);
    }

    private static void Add(Dictionary<string, FxOpenItemGroup> groups, string side, List<OpenItem> items, ILookup<Guid, JournalLine> opening, string accountingCurrency, string? only)
    {
        foreach (var item in items)
        {
            var foreign = !string.Equals(item.Currency, accountingCurrency, StringComparison.OrdinalIgnoreCase);
            var wanted = only is null || string.Equals(item.Currency, only, StringComparison.OrdinalIgnoreCase);
            if (!foreign || !wanted || item.OpenAmount == 0m)
            {
                continue;
            }

            var line = opening[item.EntryId].Where(l => l.PartnerId == item.PartnerId).OrderBy(l => l.LineNumber).FirstOrDefault();
            if (line is null)
            {
                continue;
            }

            var key = $"{side}|{item.Currency}|{line.AccountId}";
            var group = groups.TryGetValue(key, out var existing) ? existing : new FxOpenItemGroup(side, item.Currency, line.AccountId, 0m, 0m, 0);
            groups[key] = group with { Open = group.Open + item.OpenAmount, Book = group.Book + (item.OpenAmount * line.ExchangeRate), Items = group.Items + 1 };
        }
    }

    private async Task<IReadOnlyList<FxOpenItemGroup>> ReadGroupsCoreAsync(string accountingCurrency, DateOnly date, string? currency, CancellationToken cancellationToken)
    {
        var only = string.IsNullOrEmpty(currency) ? null : currency.ToUpperInvariant();
        var customers = (await customerItems.ListAsync(i => i.PostingDate <= date && OpenStatuses.Contains(i.Status), cancellationToken).ConfigureAwait(false))
            .Select(i => new OpenItem(i.JournalEntryId, i.CustomerId, i.Currency, i.OpenAmount))
            .ToList();
        var suppliers = (await supplierItems.ListAsync(i => i.PostingDate <= date && OpenStatuses.Contains(i.Status), cancellationToken).ConfigureAwait(false))
            .Select(i => new OpenItem(i.JournalEntryId, i.SupplierId, i.Currency, i.OpenAmount))
            .ToList();
        var entryIds = customers.Concat(suppliers).Select(i => i.EntryId).Distinct().ToList();
        var opening = (await lines.ListAsync(l => entryIds.Contains(l.JournalEntryId), cancellationToken).ConfigureAwait(false)).ToLookup(l => l.JournalEntryId);

        var groups = new Dictionary<string, FxOpenItemGroup>(StringComparer.Ordinal);
        Add(groups, FxRevaluationSides.Receivable, customers, opening, accountingCurrency, only);
        Add(groups, FxRevaluationSides.Payable, suppliers, opening, accountingCurrency, only);
        return [.. groups.Values];
    }

    private sealed record OpenItem(Guid EntryId, Guid PartnerId, string Currency, decimal OpenAmount);
}
