// <copyright file="AbcClassificationService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// The ABC classification of the stock items (the legacy "AbcClassificationService"): ranks the active items by the value they
/// consumed in a period (outbound movements that are not adjustments or scrap), classifies them with the Pareto rule, stores the
/// runs and records the manual class decisions. The caller saves the changes.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="movements">The stock movements.</param>
/// <param name="quants">The stock quants.</param>
/// <param name="policies">The counting policies.</param>
/// <param name="history">The stored runs and decisions.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="clock">The clock.</param>
public sealed class AbcClassificationService(
    IRepository<StockItem> items,
    IRepository<StockMovement> movements,
    IRepository<StockQuant> quants,
    IRepository<InventoryCountPolicy> policies,
    AbcHistory history,
    BinLocator locator,
    IDateTimeProvider clock)
{
    /// <summary>
    /// The movement types that are not consumption: adjustments, scrap and negative-stock settlements.
    /// </summary>
    public static readonly IReadOnlyList<string> NonConsumptionTypes =
    [
        "adjustment",
        "adjustment_out",
        StockMovement.AdjustmentOut,
        "scrap_loss",
        "SCRAP",
        "scrap",
        "negative_stock_settlement",
    ];

    /// <summary>
    /// Classifies the active items on demand; the classes are applied to the stock items unless told otherwise.
    /// </summary>
    /// <param name="periodDays">The length of the consumption period.</param>
    /// <param name="aShare">The share of class A in percent.</param>
    /// <param name="bShare">The share of classes A and B in percent.</param>
    /// <param name="persist">Whether to apply the classes to the stock items.</param>
    /// <param name="warehouseId">The warehouse to limit the classification to.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ranked items.</returns>
    public Task<IReadOnlyList<AbcRow>> ClassifyAsync(int periodDays, decimal aShare, decimal bShare, bool persist, Guid? warehouseId, CancellationToken cancellationToken) =>
        ClassifyCoreAsync(periodDays, aShare, bShare, persist, warehouseId, cancellationToken);

    /// <summary>
    /// Runs the classification and stores it as a run, with the ranked items. The settings that are not given come from the
    /// counting policy of the tenant.
    /// </summary>
    /// <param name="periodDays">The length of the consumption period, if not the policy one.</param>
    /// <param name="aShare">The share of class A, if not the policy one.</param>
    /// <param name="bShare">The share of classes A and B, if not the policy one.</param>
    /// <param name="warehouseId">The warehouse to limit the run to.</param>
    /// <param name="userId">The user that starts the run.</param>
    /// <param name="apply">Whether to apply the classes to the stock items.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored run with its ranked items.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The shares do not satisfy 0 &lt; A &lt; B &lt;= 100.</exception>
    public Task<AbcRunDto> RunAsync(int? periodDays, decimal? aShare, decimal? bShare, Guid? warehouseId, Guid? userId, bool apply, CancellationToken cancellationToken) =>
        RunCoreAsync(periodDays, aShare, bShare, warehouseId, userId, apply, cancellationToken);

    /// <summary>
    /// Sets the class of an item by hand, or releases its manual class, and records the decision.
    /// </summary>
    /// <param name="item">The stock item.</param>
    /// <param name="abcClass">The class, or <see langword="null"/> to release the manual class.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="userId">The user that takes the decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The audit row of the decision.</returns>
    public Task<AbcOverrideDto> OverrideAsync(StockItem item, string? abcClass, string reason, Guid? userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        return OverrideCoreAsync(item, abcClass, reason, userId, cancellationToken);
    }

    /// <summary>
    /// Gets the ABC settings of the tenant: its counting policy, or the defaults when it has none.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy.</returns>
    public async Task<InventoryCountPolicy> PolicyAsync(CancellationToken cancellationToken)
    {
        var stored = await policies.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return stored.FirstOrDefault() ?? new InventoryCountPolicy();
    }

    private static string ClassOf(bool isOverride, bool isNew, string? current, string newItemClass, string ranked)
    {
        var computed = isNew ? newItemClass : ranked;
        return isOverride ? current! : computed;
    }

    private static bool InWarehouse(HashSet<Guid>? warehouseBins, Guid binId) => warehouseBins?.Contains(binId) ?? true;

    private static decimal Number(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);

    private async Task<IReadOnlyList<AbcRow>> ClassifyCoreAsync(int periodDays, decimal aShare, decimal bShare, bool persist, Guid? warehouseId, CancellationToken cancellationToken)
    {
        var (rows, entities) = await RankAsync(periodDays, aShare, bShare, warehouseId, cancellationToken).ConfigureAwait(false);
        if (persist)
        {
            Apply(rows, entities);
        }

        return rows;
    }

    private async Task<AbcRunDto> RunCoreAsync(int? periodDays, decimal? aShare, decimal? bShare, Guid? warehouseId, Guid? userId, bool apply, CancellationToken cancellationToken)
    {
        var policy = await PolicyAsync(cancellationToken).ConfigureAwait(false);
        var days = periodDays ?? policy.AbcPeriodDays;
        var a = aShare ?? policy.AbcAShare;
        var b = bShare ?? policy.AbcBShare;
        if (a >= b || a <= 0m || b > 100m)
        {
            throw InventoryErrors.AbcSharesInvalid();
        }

        var (rows, entities) = await RankAsync(days, a, b, warehouseId, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var run = new InventoryAbcRun(days, a, b, now.AddDays(-days), now);
        run.Scope(companyId: null, warehouseId);
        run.SetTotals(
            rows.Sum(r => Number(r.ConsumptionValue)),
            rows.Count(r => string.Equals(r.AbcClass, AbcParetoClassifier.ClassA, StringComparison.Ordinal)),
            rows.Count(r => string.Equals(r.AbcClass, AbcParetoClassifier.ClassB, StringComparison.Ordinal)),
            rows.Count(r => string.Equals(r.AbcClass, AbcParetoClassifier.ClassC, StringComparison.Ordinal)),
            apply,
            userId);

        var stored = new List<InventoryAbcRunItem>(rows.Count);
        var dtos = new List<AbcRunItemDto>(rows.Count);
        foreach (var row in rows)
        {
            var item = new InventoryAbcRunItem(run.Id, row.StockItemId, row.Rank, Number(row.ConsumptionValue), Number(row.CumulativeShare), row.AbcClass);
            item.SetOrigin(row.PreviousClass, row.IsManualOverride, row.IsNewItem);
            stored.Add(item);
            dtos.Add(new AbcRunItemDto(row.StockItemId, row.Sku, row.Name, row.Rank, row.ConsumptionValue, row.CumulativeShare, row.AbcClass, row.PreviousClass, row.IsManualOverride, row.IsNewItem));
        }

        await history.AddRunAsync(run, stored, cancellationToken).ConfigureAwait(false);
        if (apply)
        {
            Apply(rows, entities);
        }

        return AbcRunDto.From(run, dtos);
    }

    private async Task<AbcOverrideDto> OverrideCoreAsync(StockItem item, string? abcClass, string reason, Guid? userId, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var audit = new InventoryAbcOverride(item.Id, item.AbcClass, abcClass, reason, userId, now);
        await history.AddOverrideAsync(audit, cancellationToken).ConfigureAwait(false);
        item.OverrideClass(abcClass, reason, now);
        items.Update(item);
        return AbcOverrideDto.From(audit);
    }

    private async Task<(IReadOnlyList<AbcRow> Rows, IReadOnlyDictionary<Guid, StockItem> Items)> RankAsync(int periodDays, decimal aShare, decimal bShare, Guid? warehouseId, CancellationToken cancellationToken)
    {
        var since = clock.UtcNow.AddDays(-periodDays);
        var policy = await PolicyAsync(cancellationToken).ConfigureAwait(false);
        var warehouseBins = warehouseId is { } warehouse
            ? (await locator.BinIdsOfWarehouseAsync(warehouse, cancellationToken).ConfigureAwait(false)).ToHashSet()
            : null;

        var types = NonConsumptionTypes.ToArray();
        var outbound = await movements.ListAsync(m => m.SourceLocationId != null && m.DestinationLocationId == null && m.ExecutedAt >= since, cancellationToken).ConfigureAwait(false);
        var consumption = outbound
            .Where(m => m.StockItemId is not null && m.MovementType is not null && !types.Contains(m.MovementType) && InWarehouse(warehouseBins, m.SourceLocationId!.Value))
            .GroupBy(m => m.StockItemId!.Value)
            .ToDictionary(g => g.Key, g => InventoryMath.Amount(g.Sum(m => m.TotalValuation)));

        var active = await items.ListAsync(i => i.IsActive, cancellationToken).ConfigureAwait(false);
        if (warehouseBins is not null)
        {
            var binIds = warehouseBins.ToArray();
            var stocked = await quants.ListAsync(q => binIds.Contains(q.WarehouseBinId), cancellationToken).ConfigureAwait(false);
            var stockedItems = stocked.Select(q => q.StockItemId).ToHashSet();
            active = [.. active.Where(i => stockedItems.Contains(i.Id))];
        }

        var byId = active.ToDictionary(i => i.Id);
        var entries = active.Select(i => new AbcEntry(i.Id, consumption.GetValueOrDefault(i.Id))).ToList();
        var rows = new List<AbcRow>(entries.Count);
        foreach (var ranked in AbcParetoClassifier.Classify(entries, aShare, bShare))
        {
            var item = byId[ranked.Id];
            var isOverride = item.AbcClassLocked && item.AbcClass is not null;
            var isNew = !isOverride && ranked.Value <= 0m && item.CreatedAt >= since;
            rows.Add(new AbcRow(
                item.Id,
                item.Sku,
                item.Name,
                AbcRunDto.Two(ranked.Value),
                AbcRunDto.Two(ranked.CumulativeShare),
                ClassOf(isOverride, isNew, item.AbcClass, policy.NewItemClass, ranked.AbcClass),
                ranked.Rank,
                item.AbcClass,
                isOverride,
                isNew));
        }

        return (rows, byId);
    }

    private void Apply(IReadOnlyList<AbcRow> rows, IReadOnlyDictionary<Guid, StockItem> entities)
    {
        var now = clock.UtcNow;
        foreach (var row in rows.Where(r => !r.IsManualOverride))
        {
            var item = entities[row.StockItemId];
            item.Classify(row.AbcClass, now);
            items.Update(item);
        }
    }
}
