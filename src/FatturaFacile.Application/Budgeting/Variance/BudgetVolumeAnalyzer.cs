// <copyright file="BudgetVolumeAnalyzer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>Splits the variance into volume and price, cell by cell.</summary>
/// <param name="lines">The budget lines.</param>
/// <param name="volumes">The actual volumes.</param>
/// <param name="actuals">The actuals.</param>
/// <param name="labels">The group names.</param>
public sealed class BudgetVolumeAnalyzer(IRepository<BudgetLine> lines, IRepository<BudgetActualVolume> volumes, BudgetActuals actuals, BudgetGroupLabels labels)
{
    /// <summary>Builds the analysis.</summary>
    /// <param name="version">The version.</param>
    /// <param name="throughPeriod">The last period.</param>
    /// <param name="groupBy">The grouping.</param>
    /// <param name="scope">The narrowing.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The analysis.</returns>
    public Task<BudgetVolumeVarianceDto> DecomposeAsync(BudgetVersion version, int throughPeriod, string groupBy, BudgetVarianceScope scope, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(version);
        ArgumentNullException.ThrowIfNull(scope);
        return DecomposeCoreAsync(version, throughPeriod, groupBy, scope, cancellationToken);
    }

    private static BudgetVolumeCell At(Dictionary<BudgetLineKey, BudgetVolumeCell> cells, BudgetLineKey key)
    {
        if (!cells.TryGetValue(key, out var cell))
        {
            cell = new BudgetVolumeCell(key);
            cells.Add(key, cell);
        }

        return cell;
    }

    private static BudgetVolumeRowDto Row(string key, BudgetVolumeGroup group, BudgetDimension? name, bool byAccount)
    {
        var variance = group.Actual - group.Budget;
        var split = group.Volume is not null;
        var effects = byAccount && split ? BudgetVarianceMath.Effects(group.SplitBudget, group.SplitActual, group.BudgetQuantity, group.ActualQuantity) : null;
        return new BudgetVolumeRowDto
        {
            Key = key,
            Code = string.IsNullOrEmpty(name?.Code) ? null : name.Code,
            Label = name?.Name ?? string.Empty,
            Budget = BudgetNumbers.Amount(group.Budget),
            Actual = BudgetNumbers.Amount(group.Actual),
            Variance = BudgetNumbers.Amount(variance),
            IsFavorable = byAccount && name?.IsRevenue == true ? variance >= 0m : variance <= 0m,
            BudgetQuantity = byAccount && split ? BudgetNumbers.Quantity(group.BudgetQuantity) : null,
            ActualQuantity = byAccount && split ? BudgetNumbers.Quantity(group.ActualQuantity) : null,
            BudgetPrice = BudgetNumbers.Price(effects?.BudgetPrice),
            ActualPrice = BudgetNumbers.Price(effects?.ActualPrice),
            VolumeVariance = group.Volume is { } volume ? BudgetNumbers.Amount(volume) : null,
            PriceVariance = split ? BudgetNumbers.Amount(group.Price) : null,
            UndecomposedVariance = BudgetNumbers.Amount(group.Undecomposed),
            Decomposable = split,
        };
    }

    private async Task<Dictionary<BudgetLineKey, BudgetVolumeCell>> CellsAsync(BudgetVersion version, int throughPeriod, BudgetVarianceScope scope, CancellationToken cancellationToken)
    {
        var versionId = version.Id;
        var budget = await lines.ListAsync(l => l.VersionId == versionId && l.Period <= throughPeriod, cancellationToken).ConfigureAwait(false);
        var cells = new Dictionary<BudgetLineKey, BudgetVolumeCell>();
        foreach (var line in budget)
        {
            var key = new BudgetLineKey(line.AccountId, line.CostCenterId, line.ProjectId);
            if (!scope.Matches(key))
            {
                continue;
            }

            var cell = At(cells, key);
            cell.Budget += line.Amount;
            cell.QuantityMissing |= line.Quantity is null;
            cell.BudgetQuantity = line.Quantity is { } quantity ? (cell.BudgetQuantity ?? 0m) + quantity : cell.BudgetQuantity;
        }

        var budgeted = cells.Keys.Select(k => k.AccountId).ToHashSet();
        var first = BudgetPeriods.FirstMonth(version);
        var end = BudgetPeriods.PeriodEnd(version, throughPeriod);
        foreach (var row in await actuals.MonthlyAsync(first, end, cancellationToken).ConfigureAwait(false))
        {
            if (budgeted.Contains(row.Key.AccountId) && scope.Matches(row.Key))
            {
                At(cells, row.Key).Actual += row.Amount;
            }
        }

        var months = Enumerable.Range(0, throughPeriod).Select(i => first.AddMonths(i).ToString("yyyy-MM", CultureInfo.InvariantCulture)).ToArray();
        Guid[] accounts = [.. budgeted];
        var recorded = await volumes.ListAsync(v => months.Contains(v.Month) && accounts.Contains(v.AccountId), cancellationToken).ConfigureAwait(false);
        foreach (var volume in recorded)
        {
            var key = new BudgetLineKey(volume.AccountId, volume.CostCenterId, volume.ProjectId);
            if (scope.Matches(key))
            {
                var cell = At(cells, key);
                cell.ActualQuantity = (cell.ActualQuantity ?? 0m) + volume.Quantity;
            }
        }

        return cells;
    }

    private async Task<BudgetVolumeVarianceDto> DecomposeCoreAsync(BudgetVersion version, int throughPeriod, string groupBy, BudgetVarianceScope scope, CancellationToken cancellationToken)
    {
        var cells = await CellsAsync(version, throughPeriod, scope, cancellationToken).ConfigureAwait(false);
        var groups = new Dictionary<string, BudgetVolumeGroup>(StringComparer.Ordinal);
        foreach (var cell in cells.Values)
        {
            var key = BudgetGroupLabels.KeyOf(groupBy, cell.Key, period: 0);
            if (!groups.TryGetValue(key, out var group))
            {
                group = new BudgetVolumeGroup();
                groups.Add(key, group);
            }

            group.Add(cell);
        }

        var names = await labels.OfAsync(groupBy, groups.Keys, cancellationToken).ConfigureAwait(false);
        var byAccount = string.Equals(groupBy, BudgetVarianceGroupings.Account, StringComparison.Ordinal);
        BudgetVolumeRowDto[] rows =
        [
            .. groups.Select(g => Row(g.Key, g.Value, names.GetValueOrDefault(g.Key), byAccount)).OrderBy(r => r.Code + r.Label, StringComparer.Ordinal),
        ];
        var budget = groups.Values.Sum(g => g.Budget);
        var actual = groups.Values.Sum(g => g.Actual);
        var totals = new BudgetVolumeTotalsDto(
            BudgetNumbers.Amount(budget),
            BudgetNumbers.Amount(actual),
            BudgetNumbers.Amount(actual - budget),
            BudgetNumbers.Amount(groups.Values.Sum(g => g.Volume ?? 0m)),
            BudgetNumbers.Amount(groups.Values.Sum(g => g.Price)),
            BudgetNumbers.Amount(groups.Values.Sum(g => g.Undecomposed)));
        return new BudgetVolumeVarianceDto(version.Id, throughPeriod, groupBy, rows, totals);
    }
}
