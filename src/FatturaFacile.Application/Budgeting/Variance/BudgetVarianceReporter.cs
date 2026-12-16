// <copyright file="BudgetVarianceReporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>Budget against the general ledger for the accounts a version budgets.</summary>
/// <param name="lines">The budget lines.</param>
/// <param name="settings">The settings.</param>
/// <param name="actuals">The actuals.</param>
/// <param name="labels">The group names.</param>
public sealed class BudgetVarianceReporter(IRepository<BudgetLine> lines, IRepository<BudgetSetting> settings, BudgetActuals actuals, BudgetGroupLabels labels)
{
    /// <summary>Builds the report.</summary>
    /// <param name="version">The version.</param>
    /// <param name="throughPeriod">The last period, 1 to 12.</param>
    /// <param name="groupBy">The grouping.</param>
    /// <param name="scope">The narrowing.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public Task<BudgetVarianceDto> ReportAsync(BudgetVersion version, int throughPeriod, string groupBy, BudgetVarianceScope scope, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(version);
        ArgumentNullException.ThrowIfNull(scope);
        return ReportCoreAsync(version, throughPeriod, groupBy, scope, cancellationToken);
    }

    private static int Compare(string groupBy, BudgetVarianceRowDto left, BudgetVarianceRowDto right) =>
        string.Equals(groupBy, BudgetVarianceGroupings.Period, StringComparison.Ordinal)
            ? int.Parse(left.Key, CultureInfo.InvariantCulture).CompareTo(int.Parse(right.Key, CultureInfo.InvariantCulture))
            : string.CompareOrdinal(left.Code + left.Label, right.Code + right.Label);

    private static BudgetVarianceAmounts At(Dictionary<string, BudgetVarianceAmounts> groups, string key)
    {
        if (!groups.TryGetValue(key, out var group))
        {
            group = new BudgetVarianceAmounts();
            groups.Add(key, group);
        }

        return group;
    }

    private static BudgetVarianceDto Present(
        BudgetVersion version,
        int throughPeriod,
        string groupBy,
        Dictionary<string, BudgetVarianceAmounts> groups,
        IReadOnlyDictionary<string, BudgetDimension> names,
        BudgetSetting setting)
    {
        var byAccount = string.Equals(groupBy, BudgetVarianceGroupings.Account, StringComparison.Ordinal);
        var result = new List<BudgetVarianceRowDto>(groups.Count);
        var adverse = 0m;
        var favorable = 0m;
        foreach (var (key, group) in groups)
        {
            var variance = group.Right - group.Left;
            var name = names.GetValueOrDefault(key);
            var isFavorable = byAccount && name?.IsRevenue == true ? variance >= 0m : variance <= 0m;
            if (byAccount)
            {
                favorable += isFavorable ? Math.Abs(variance) : 0m;
                adverse += isFavorable ? 0m : Math.Abs(variance);
            }

            result.Add(new BudgetVarianceRowDto(
                key,
                string.IsNullOrEmpty(name?.Code) ? null : name.Code,
                name?.Name ?? string.Empty,
                BudgetNumbers.Amount(group.Left),
                BudgetNumbers.Amount(group.Right),
                BudgetNumbers.Amount(variance),
                BudgetVarianceMath.Percent(variance, group.Left),
                isFavorable,
                BudgetVarianceMath.TrafficLight(variance, group.Left, isFavorable, setting.AmberThresholdPercent, setting.RedThresholdPercent),
                variance switch { > 0m => "over", < 0m => "under", _ => "on_budget" }));
        }

        result.Sort((left, right) => Compare(groupBy, left, right));
        var budget = groups.Values.Sum(g => g.Left);
        var actual = groups.Values.Sum(g => g.Right);
        var totals = new BudgetVarianceTotalsDto(
            BudgetNumbers.Amount(budget),
            BudgetNumbers.Amount(actual),
            BudgetNumbers.Amount(actual - budget),
            BudgetVarianceMath.Percent(actual - budget, budget),
            BudgetNumbers.Amount(adverse),
            BudgetNumbers.Amount(favorable));
        var thresholds = new BudgetThresholdsDto(BudgetNumbers.Amount(setting.AmberThresholdPercent), BudgetNumbers.Amount(setting.RedThresholdPercent));
        return new BudgetVarianceDto(version.Id, throughPeriod, groupBy, thresholds, result, totals);
    }

    private async Task<BudgetVarianceDto> ReportCoreAsync(BudgetVersion version, int throughPeriod, string groupBy, BudgetVarianceScope scope, CancellationToken cancellationToken)
    {
        var versionId = version.Id;
        var all = await lines.ListAsync(l => l.VersionId == versionId, cancellationToken).ConfigureAwait(false);
        var budgeted = all.Select(l => l.AccountId).ToHashSet();
        var groups = new Dictionary<string, BudgetVarianceAmounts>(StringComparer.Ordinal);
        foreach (var line in all.Where(l => l.Period <= throughPeriod))
        {
            var key = new BudgetLineKey(line.AccountId, line.CostCenterId, line.ProjectId);
            if (scope.Matches(key))
            {
                At(groups, BudgetGroupLabels.KeyOf(groupBy, key, line.Period)).Left += line.Amount;
            }
        }

        var rows = await actuals.MonthlyAsync(BudgetPeriods.FirstMonth(version), BudgetPeriods.PeriodEnd(version, throughPeriod), cancellationToken).ConfigureAwait(false);
        foreach (var row in rows.Where(r => budgeted.Contains(r.Key.AccountId) && scope.Matches(r.Key)))
        {
            if (BudgetPeriods.PeriodOfMonth(version, row.Month) is { } period && period <= throughPeriod)
            {
                At(groups, BudgetGroupLabels.KeyOf(groupBy, row.Key, period)).Right += row.Amount;
            }
        }

        var names = await labels.OfAsync(groupBy, groups.Keys, cancellationToken).ConfigureAwait(false);
        var setting = (await settings.ListAsync(_ => true, cancellationToken).ConfigureAwait(false)).FirstOrDefault() ?? new BudgetSetting();
        return Present(version, throughPeriod, groupBy, groups, names, setting);
    }
}
