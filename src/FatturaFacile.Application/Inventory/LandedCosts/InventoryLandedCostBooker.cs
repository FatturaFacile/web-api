// <copyright file="InventoryLandedCostBooker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Procurement.Settings;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// Checks the date of a landed cost against the closed inventory periods and books its entry (the legacy "InventoryRevaluationService":
/// stock on hand, goods already sold and purchase price variance against the landed cost clearing account). An entry is booked when the
/// shares do not add up to zero; a reversal books the mirror entry.
/// </summary>
/// <param name="poster">The ledger source poster.</param>
/// <param name="accounts">The default accounts, created on first use.</param>
/// <param name="settings">The procurement settings.</param>
/// <param name="closings">The inventory period closings.</param>
/// <param name="items">The stock items.</param>
/// <param name="categories">The item categories.</param>
public sealed class InventoryLandedCostBooker(
    LedgerSourcePoster poster,
    LedgerDefaultAccounts accounts,
    ProcurementSettingsService settings,
    IRepository<InventoryPeriodClosing> closings,
    IRepository<StockItem> items,
    IRepository<StockItemCategory> categories)
{
    private const string CogsCode = "5000";
    private const string VarianceCode = "5010";
    private const string ClearingName = "Landed costs clearing";

    /// <summary>
    /// Fails when the date is inside a closed inventory period: the closing froze that valuation.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <param name="field">The field that holds the date, for the error.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the date is open.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The date is in a closed period.</exception>
    public async Task AssertOpenAsync(DateOnly date, string field, CancellationToken cancellationToken)
    {
        if (await closings.AnyAsync(c => c.Status == InventoryPeriodClosing.Closed && c.PeriodStart <= date && c.PeriodEnd >= date, cancellationToken).ConfigureAwait(false))
        {
            throw Shared.InventoryLandedCostErrors.InClosedPeriod(date, field);
        }
    }

    /// <summary>
    /// Books the entry of a landed cost document.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <param name="shares">The shares: the item and what went to the stock on hand, the goods sold and the variance (negative on a reversal).</param>
    /// <param name="date">The date of the entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, or <see langword="null"/> when the shares add up to zero.</returns>
    public Task<Guid?> PostAsync(InventoryLandedCostDocument document, IReadOnlyList<(Guid ItemId, decimal ToInventory, decimal ToCogs, decimal ToVariance)> shares, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(shares);
        return PostCoreAsync(document, shares, date, cancellationToken);
    }

    private static void Add(Dictionary<Guid, decimal> net, Guid account, decimal amount)
    {
        if (amount != 0m)
        {
            net[account] = net.GetValueOrDefault(account) + amount;
        }
    }

    private async Task<Guid?> PostCoreAsync(InventoryLandedCostDocument document, IReadOnlyList<(Guid ItemId, decimal ToInventory, decimal ToCogs, decimal ToVariance)> shares, DateOnly date, CancellationToken cancellationToken)
    {
        var total = shares.Sum(s => s.ToInventory + s.ToCogs + s.ToVariance);
        if (total == 0m)
        {
            return null;
        }

        var itemIds = shares.Select(s => s.ItemId).Distinct().ToArray();
        var stock = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var categoryIds = stock.Values.Select(i => i.CategoryId).Distinct().ToArray();
        var byCategory = (await categories.ListAsync(c => categoryIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var inventoryDefault = await accounts.InventoryAsync(cancellationToken).ConfigureAwait(false);
        var cogsDefault = await accounts.ByCodeAsync(CogsCode, "Cost of goods sold", LedgerAccountTypes.Expense, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
        var varianceDefault = await accounts.ByCodeAsync(VarianceCode, "Purchase price variance", LedgerAccountTypes.Expense, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
        var clearingCode = (await settings.ForTenantAsync(cancellationToken).ConfigureAwait(false)).LandedCostClearingAccountCode;
        var clearingDefault = await accounts.LiabilityAsync(clearingCode, ClearingName, cancellationToken).ConfigureAwait(false);

        var net = new Dictionary<Guid, decimal>();
        Guid? clearing = null;
        foreach (var (itemId, toInventory, toCogs, toVariance) in shares)
        {
            var category = stock.TryGetValue(itemId, out var item) ? byCategory.GetValueOrDefault(item.CategoryId) : null;
            clearing ??= category?.LandedCostClearingAccountId;
            Add(net, category?.InventoryAccountId ?? inventoryDefault, toInventory);
            Add(net, category?.CogsAccountId ?? cogsDefault, toCogs);
            Add(net, category?.PpvAccountId ?? varianceDefault, toVariance);
        }

        var lines = net
            .Where(pair => pair.Value != 0m)
            .Select(pair => new JournalPostingLine
            {
                AccountId = pair.Key,
                DebitAmount = Math.Max(0m, pair.Value),
                CreditAmount = Math.Max(0m, -pair.Value),
                Description = string.Format(CultureInfo.InvariantCulture, "Landed cost {0}", document.Number),
            })
            .ToList();
        lines.Add(new JournalPostingLine
        {
            AccountId = clearing ?? clearingDefault,
            DebitAmount = Math.Max(0m, -total),
            CreditAmount = Math.Max(0m, total),
            Description = string.Format(CultureInfo.InvariantCulture, "Landed cost {0}: clearing", document.Number),
        });
        var posted = await poster.PostAsync(
            new SourcePosting(JournalTypes.LandedCostSource, document.Id, date, string.Format(CultureInfo.InvariantCulture, "Landed cost {0}", document.Number), lines, document.Number),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }
}
