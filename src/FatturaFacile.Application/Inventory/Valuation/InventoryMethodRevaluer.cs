// <copyright file="InventoryMethodRevaluer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.LandedCosts;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Revalues the stock on hand of an item after its valuation method or, for standard cost, its standard cost changed (the legacy
/// "InventoryRevaluationService::revalueMethodChange"): the difference between the new and the old value of the stock is booked against the
/// cost of goods sold. The history of the stock movements is never changed.
/// </summary>
/// <param name="quants">The stock quants.</param>
/// <param name="revaluations">The inventory revaluations.</param>
/// <param name="categories">The item categories.</param>
/// <param name="reporter">The stock valuation reporter.</param>
/// <param name="booker">The landed cost booker, which guards the closed inventory periods.</param>
/// <param name="poster">The ledger source poster.</param>
/// <param name="accounts">The default accounts, created on first use.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The revaluation reads the stock, values it, guards the closed periods and posts the entry.")]
public sealed class InventoryMethodRevaluer(
    IRepository<StockQuant> quants,
    IRepository<InventoryRevaluation> revaluations,
    IRepository<StockItemCategory> categories,
    StockValuationReporter reporter,
    InventoryLandedCostBooker booker,
    LedgerSourcePoster poster,
    LedgerDefaultAccounts accounts,
    ITenantCalendar calendar,
    IDateTimeProvider clock)
{
    private const string CogsCode = "5000";
    private const string DateField = "valuation_method";

    /// <summary>
    /// Gets the value of the stock on hand of an item with a method now.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="method">The canonical method.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stock on hand and its value, rounded to cents.</returns>
    public Task<(decimal OnHand, decimal Value)> ValueOnHandAsync(StockItem item, string method, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(method);
        return ValueCoreAsync(item, method, cancellationToken);
    }

    /// <summary>
    /// Revalues the stock after a change; nothing is saved.
    /// </summary>
    /// <param name="item">The item, already changed.</param>
    /// <param name="oldMethod">The method that applied before.</param>
    /// <param name="oldValue">The value of the stock before.</param>
    /// <param name="newMethod">The method that applies now.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revaluation, or <see langword="null"/> when there is no stock on hand.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The value changed and today is in a closed inventory period.</exception>
    public Task<InventoryRevaluation?> RevalueAsync(StockItem item, string oldMethod, decimal oldValue, string newMethod, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(oldMethod);
        ArgumentNullException.ThrowIfNull(newMethod);
        return RevalueCoreAsync(item, oldMethod, oldValue, newMethod, cancellationToken);
    }

    private async Task<(decimal OnHand, decimal Value)> ValueCoreAsync(StockItem item, string method, CancellationToken cancellationToken)
    {
        var itemId = item.Id;
        var onHand = InventoryMath.Quantity((await quants.ListAsync(q => q.StockItemId == itemId, cancellationToken).ConfigureAwait(false)).Sum(q => q.QuantityOnHand));
        if (onHand <= 0m)
        {
            return (onHand, 0m);
        }

        var cost = await reporter.UnitCostAtAsync(item, method, clock.UtcNow, onHand, cancellationToken).ConfigureAwait(false);
        return (onHand, InventoryMath.Amount(onHand * cost.UnitCost));
    }

    private async Task<InventoryRevaluation?> RevalueCoreAsync(StockItem item, string oldMethod, decimal oldValue, string newMethod, CancellationToken cancellationToken)
    {
        var (onHand, newValue) = await ValueCoreAsync(item, newMethod, cancellationToken).ConfigureAwait(false);
        if (onHand <= 0m)
        {
            return null;
        }

        var delta = InventoryMath.Amount(newValue - oldValue);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        if (delta != 0m)
        {
            await booker.AssertOpenAsync(today, DateField, cancellationToken).ConfigureAwait(false);
        }

        var revaluation = new InventoryRevaluation(InventoryRevaluation.MethodChangeSource, item.Id, today, delta, -delta, 0m);
        revaluation.AssignCompany(item.CompanyId);
        await revaluations.AddAsync(revaluation, cancellationToken).ConfigureAwait(false);
        if (delta != 0m)
        {
            revaluation.LinkJournal(await PostAsync(revaluation, item, oldMethod, newMethod, today, delta, cancellationToken).ConfigureAwait(false));
        }

        return revaluation;
    }

    private async Task<Guid> PostAsync(InventoryRevaluation revaluation, StockItem item, string oldMethod, string newMethod, DateOnly today, decimal delta, CancellationToken cancellationToken)
    {
        var category = await categories.GetByIdAsync(item.CategoryId, cancellationToken).ConfigureAwait(false);
        var inventory = category?.InventoryAccountId ?? await accounts.InventoryAsync(cancellationToken).ConfigureAwait(false);
        var cogs = category?.CogsAccountId ?? await accounts.ByCodeAsync(CogsCode, "Cost of goods sold", LedgerAccountTypes.Expense, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
        var description = string.Format(CultureInfo.InvariantCulture, "Inventory revaluation {0} ({1} -> {2})", item.Sku, oldMethod, newMethod);
        var lines = new List<JournalPostingLine>
        {
            new() { AccountId = inventory, DebitAmount = Math.Max(0m, delta), CreditAmount = Math.Max(0m, -delta), Description = description },
            new() { AccountId = cogs, DebitAmount = Math.Max(0m, -delta), CreditAmount = Math.Max(0m, delta), Description = description + ": offset" },
        };
        var posted = await poster.PostAsync(
            new SourcePosting(JournalTypes.InventoryRevaluationSource, revaluation.Id, today, description, lines, item.Sku),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }
}
