// <copyright file="OptimizationRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The optimization runner.</summary>
/// <param name="data">The data.</param>
/// <param name="policies">The policies.</param>
/// <param name="classifications">The classifications.</param>
/// <param name="seasonalIndices">The seasonal indices.</param>
/// <param name="calculations">The calculations.</param>
/// <param name="suggestions">The suggestions.</param>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "Injected dependencies.")]
public sealed class OptimizationRunner(
    OptimizationData data,
    OptimizationPolicyStore policies,
    IRepository<AbcXyzClassification> classifications,
    IRepository<SeasonalIndex> seasonalIndices,
    IRepository<SafetyStockCalculation> calculations,
    IRepository<TransferSuggestion> suggestions,
    IRepository<StockReorderRule> rules,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    private const int SeasonalityMonths = 24;

    /// <summary>Runs the run async operation.</summary>
    /// <param name="onlyWarehouseId">The only warehouse id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<RecalculationSummaryDto> RunAsync(Guid? onlyWarehouseId, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var empty = new RecalculationSummaryDto(today.Year, today.Month, 0, 0, 0);
        var warehouses = await data.WarehousesAsync(only: null, cancellationToken).ConfigureAwait(false);
        if (warehouses.Count == 0 || (onlyWarehouseId is not null && warehouses.All(w => w.Id != onlyWarehouseId)))
        {
            return empty;
        }

        var snapshot = await SnapshotAsync(today, warehouses, cancellationToken).ConfigureAwait(false);
        var classified = OptimizationClassifier.Classify(snapshot);
        var seasonal = OptimizationSeasonality.Build(snapshot);
        var inputs = await InputsAsync(snapshot, cancellationToken).ConfigureAwait(false);
        var rows = OptimizationCalculator.Calculate(snapshot, classified, seasonal, inputs);
        var balance = Balance(snapshot, rows);

        bool InScope(Guid? warehouseId) => onlyWarehouseId is null || warehouseId is null || warehouseId == onlyWarehouseId;
        var newClassifications = classified.Select(c => c.Row).Where(r => InScope(r.WarehouseId)).ToList();
        var newRows = rows.Where(r => InScope(r.WarehouseId)).ToList();
        await ReplaceAsync(today, onlyWarehouseId, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        foreach (var row in newClassifications)
        {
            row.CreatedAt = now;
            await classifications.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        foreach (var row in seasonal.Where(s => InScope(s.WarehouseId)))
        {
            row.CreatedAt = now;
            await seasonalIndices.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        var created = await StoreAsync(newRows, balance, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new RecalculationSummaryDto(today.Year, today.Month, newClassifications.Count, newRows.Count, created);
    }

    private static IReadOnlyDictionary<(Guid Item, Guid Warehouse), EchelonNeed> Balance(OptimizationSnapshot snapshot, IReadOnlyList<SafetyStockCalculation> rows)
    {
        var hubs = snapshot.Warehouses.ToDictionary(w => w.Id, w => w.IsPrimary);
        var positions = rows.Select(r => new EchelonPosition(
            r.StockItemId,
            r.WarehouseId,
            hubs[r.WarehouseId],
            (double)r.AvailableStockQty,
            (double)r.ReorderPointQty,
            (double)r.SafetyStockQty,
            (double)r.EconomicOrderQuantity,
            r.SeasonalDailyDemand,
            snapshot.Policies[r.WarehouseId].ExcessStockDays,
            (double)r.OrderingCost,
            (double)r.UnitCost,
            (double)r.UnitHoldingCost)).ToList();
        return EchelonBalancer.Balance(positions, snapshot.Default.ExcessStockDays);
    }

    private static TransferSuggestion Suggestion(SafetyStockCalculation row, EchelonTransfer transfer) => new()
    {
        CreatedAt = row.CreatedAt,
        StockItemId = row.StockItemId,
        ItemSku = row.ItemSku,
        ItemName = row.ItemName,
        SourceWarehouseId = transfer.SourceWarehouseId,
        DestinationWarehouseId = row.WarehouseId,
        SuggestedQty = (decimal)transfer.Quantity,
        SourceAvailableQty = Math.Round((decimal)transfer.SourceAvailable, 4, MidpointRounding.AwayFromZero),
        SourceExcessQty = Math.Round((decimal)transfer.SourceExcess, 4, MidpointRounding.AwayFromZero),
        DestinationCurrentQty = row.AvailableStockQty,
        DestinationRop = row.ReorderPointQty,
        EstimatedTransferCost = (decimal)transfer.Cost,
        EstimatedPoSavings = (decimal)transfer.Savings,
        CalculationDate = row.CalculationDate,
    };

    private async Task<OptimizationSnapshot> SnapshotAsync(DateOnly today, IReadOnlyList<Warehouse> warehouses, CancellationToken cancellationToken)
    {
        var fallback = await policies.DefaultAsync(cancellationToken).ConfigureAwait(false);
        var perWarehouse = new Dictionary<Guid, OptimizationPolicy>();
        foreach (var warehouse in warehouses)
        {
            perWarehouse[warehouse.Id] = await policies.ForWarehouseAsync(warehouse.Id, cancellationToken).ConfigureAwait(false);
        }

        var firstOfMonth = new DateOnly(today.Year, today.Month, 1);
        var history = Math.Max(SeasonalityMonths, perWarehouse.Values.Append(fallback).Max(p => p.LookbackMonths));
        var start = firstOfMonth.AddMonths(-history);
        var end = firstOfMonth.AddDays(-1);
        var eligible = warehouses.Select(w => w.Id).ToHashSet();
        var items = await data.ItemsAsync(cancellationToken).ConfigureAwait(false);
        var demand = (await data.OutboundAsync(start, end, cancellationToken).ConfigureAwait(false))
            .Where(d => eligible.Contains(d.Key.Warehouse) && items.ContainsKey(d.Key.Item))
            .ToDictionary(d => d.Key, d => d.Value);
        var stock = (await data.StockAsync(cancellationToken).ConfigureAwait(false))
            .Where(s => eligible.Contains(s.Key.Warehouse) && items.ContainsKey(s.Key.Item))
            .ToDictionary(s => s.Key, s => s.Value);
        return new OptimizationSnapshot(today, warehouses, fallback, perWarehouse, items, demand, stock, start, end);
    }

    private async Task<ReplenishmentInputs> InputsAsync(OptimizationSnapshot snapshot, CancellationToken cancellationToken)
    {
        var leadTimes = await data.LeadTimesAsync(snapshot.HistoryStart, snapshot.Items, cancellationToken).ConfigureAwait(false);
        var catalogue = await data.CatalogueTermsAsync(cancellationToken).ConfigureAwait(false);
        var configured = await rules.ListAsync(r => r.LeadTimeDays > 0, cancellationToken).ConfigureAwait(false);
        var ruleLeadTimes = configured.GroupBy(r => (r.StockItemId, r.WarehouseId)).ToDictionary(g => g.Key, g => g.First().LeadTimeDays);
        var approved = await suggestions.ListAsync(s => s.Status == OptimizationVocabulary.TransferApproved, cancellationToken).ConfigureAwait(false);
        return new ReplenishmentInputs(leadTimes, ruleLeadTimes, catalogue, approved);
    }

    private async Task ReplaceAsync(DateOnly today, Guid? only, CancellationToken cancellationToken)
    {
        // The figures of the month (classifications), of the day (parameters) and the undecided suggestions are superseded.
        var oldClassifications = await classifications
            .ListAsync(c => c.PeriodYear == today.Year && c.PeriodMonth == today.Month, cancellationToken)
            .ConfigureAwait(false);
        foreach (var row in oldClassifications.Where(c => only == null || c.WarehouseId == null || c.WarehouseId == only))
        {
            classifications.Remove(row);
        }

        foreach (var row in await seasonalIndices.ListAsync(s => only == null || s.WarehouseId == only, cancellationToken).ConfigureAwait(false))
        {
            seasonalIndices.Remove(row);
        }

        // A calculation already turned into a requisition draft keeps its history through the draft record.
        foreach (var row in await calculations.ListAsync(c => c.CalculationDate == today && (only == null || c.WarehouseId == only), cancellationToken).ConfigureAwait(false))
        {
            calculations.Remove(row);
        }

        var pending = await suggestions
            .ListAsync(s => s.Status == OptimizationVocabulary.TransferPending && (only == null || s.DestinationWarehouseId == only), cancellationToken)
            .ConfigureAwait(false);
        foreach (var row in pending)
        {
            suggestions.Remove(row);
        }
    }

    private async Task<int> StoreAsync(
        List<SafetyStockCalculation> rows,
        IReadOnlyDictionary<(Guid Item, Guid Warehouse), EchelonNeed> balance,
        CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var count = 0;
        foreach (var row in rows)
        {
            row.CreatedAt = now;
            if (balance.TryGetValue((row.StockItemId, row.WarehouseId), out var need))
            {
                row.NeededQty = Math.Round((decimal)need.NeededQuantity, 4, MidpointRounding.AwayFromZero);
                row.SuggestedPoQty = Math.Round((decimal)need.PurchaseQuantity, 4, MidpointRounding.AwayFromZero);
                row.SuggestedAction = need.TransferredQuantity > 0 ? OptimizationVocabulary.ActionInternalTransfer : OptimizationVocabulary.ActionExternalPo;
                foreach (var transfer in need.Transfers)
                {
                    await suggestions.AddAsync(Suggestion(row, transfer), cancellationToken).ConfigureAwait(false);
                    count++;
                }
            }

            await calculations.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        return count;
    }
}
