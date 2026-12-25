// <copyright file="FixedAssetRegister.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Reads the movements of the fixed assets from asset management, statutory book.</summary>
/// <param name="assets">The assets.</param>
/// <param name="categories">The categories.</param>
/// <param name="schedules">The depreciation schedules.</param>
/// <param name="disposals">The disposals.</param>
public sealed class FixedAssetRegister(
    IRepository<ManagedAsset> assets,
    IRepository<AssetCategory> categories,
    IRepository<DepreciationSchedule> schedules,
    IRepository<AssetDisposal> disposals)
{
    /// <summary>Builds the table of a year.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The table, or <see langword="null"/> when there are no assets.</returns>
    public async Task<JsonObject?> TableAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var held = (await assets.ListAsync(a => a.Status != "draft", cancellationToken).ConfigureAwait(false))
            .Where(a => (a.CapitalizationDate ?? a.AcquisitionDate) <= to && (a.DisposalDate is null || a.DisposalDate >= from))
            .ToList();
        if (held.Count == 0)
        {
            return null;
        }

        var names = (await categories.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var depreciation = (await schedules.ListAsync(s => s.LedgerType == "statutory", cancellationToken).ConfigureAwait(false)).ToLookup(s => s.AssetId);
        var sold = (await disposals.ListAsync(d => d.DisposalDate >= from && d.DisposalDate <= to, cancellationToken).ConfigureAwait(false))
            .ToLookup(d => d.AssetId);
        var fromPeriod = from.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        var toPeriod = to.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        var movements = new Dictionary<Guid, FixedAssetMovement>();
        foreach (var asset in held)
        {
            if (!movements.TryGetValue(asset.CategoryId, out var movement))
            {
                movements[asset.CategoryId] = movement = new FixedAssetMovement();
            }

            Add(movement, asset, depreciation[asset.Id], sold[asset.Id].FirstOrDefault(), from, (fromPeriod, toPeriod));
        }

        return Table(movements, names);
    }

    private static void Add(
        FixedAssetMovement movement,
        ManagedAsset asset,
        IEnumerable<DepreciationSchedule> schedule,
        AssetDisposal? disposal,
        DateOnly from,
        (string From, string To) periods)
    {
        var cost = asset.CapitalizedCost > 0m ? asset.CapitalizedCost : asset.AcquisitionCost;
        if ((asset.CapitalizationDate ?? asset.AcquisitionDate) < from)
        {
            movement.OpeningCost += cost;
        }
        else
        {
            movement.Additions += cost;
        }

        var lines = schedule.ToList();
        movement.Depreciation += lines
            .Where(l => string.CompareOrdinal(l.PeriodCode, periods.From) >= 0 && string.CompareOrdinal(l.PeriodCode, periods.To) <= 0)
            .Sum(l => l.DepreciationAmount);
        if (disposal is not null)
        {
            movement.DisposalsCost += disposal.AssetCostAtDisposal;
            movement.DisposalsAccumulated += disposal.AccumulatedDepreciationAtDisposal;
            return;
        }

        var later = lines.Where(l => string.CompareOrdinal(l.PeriodCode, periods.To) > 0).Sum(l => l.DepreciationAmount);
        movement.ClosingAccumulated += asset.AccumulatedDepreciation - later;
        movement.Revaluations += asset.RevaluationSurplusTotal;
        movement.Impairments += asset.ImpairmentLossTotal;
    }

    private static JsonObject Table(Dictionary<Guid, FixedAssetMovement> movements, Dictionary<Guid, AssetCategory> categories)
    {
        var rows = new JsonArray();
        var totals = new Dictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var (id, movement) in movements)
        {
            var category = categories.GetValueOrDefault(id);
            var row = new JsonObject
            {
                ["category_id"] = id.ToString(),
                ["category"] = category?.Name ?? id.ToString(),
                ["asset_type"] = category?.AssetType ?? "tangible",
            };
            foreach (var (column, amount) in movement.Columns())
            {
                row[column] = SfMoney.Text(amount);
                totals.Accumulate(column, amount);
            }

            rows.Add(row);
        }

        return new JsonObject
        {
            ["source"] = "asset_management",
            ["available"] = true,
            ["fallback"] = false,
            ["rows"] = rows,
            ["totals"] = new JsonObject(totals.Select(p => KeyValuePair.Create(p.Key, (JsonNode?)SfMoney.Text(p.Value)))),
        };
    }
}
