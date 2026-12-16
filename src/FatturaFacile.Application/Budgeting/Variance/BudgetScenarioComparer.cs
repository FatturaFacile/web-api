// <copyright file="BudgetScenarioComparer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>Puts the budgets of two versions side by side.</summary>
/// <param name="lines">The budget lines.</param>
/// <param name="labels">The group names.</param>
public sealed class BudgetScenarioComparer(IRepository<BudgetLine> lines, BudgetGroupLabels labels)
{
    /// <summary>Compares the versions.</summary>
    /// <param name="baseVersion">The base.</param>
    /// <param name="scenario">The other version.</param>
    /// <param name="throughPeriod">The last period.</param>
    /// <param name="groupBy">The grouping.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The comparison.</returns>
    public Task<BudgetCompareDto> CompareAsync(BudgetVersion baseVersion, BudgetVersion scenario, int throughPeriod, string groupBy, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(baseVersion);
        ArgumentNullException.ThrowIfNull(scenario);
        return CompareCoreAsync(baseVersion.Id, scenario.Id, throughPeriod, groupBy, cancellationToken);
    }

    private async Task<BudgetCompareDto> CompareCoreAsync(Guid baseId, Guid scenarioId, int throughPeriod, string groupBy, CancellationToken cancellationToken)
    {
        var all = await lines.ListAsync(l => (l.VersionId == baseId || l.VersionId == scenarioId) && l.Period <= throughPeriod, cancellationToken).ConfigureAwait(false);
        var groups = new Dictionary<string, BudgetVarianceAmounts>(StringComparer.Ordinal);
        foreach (var line in all)
        {
            var key = BudgetGroupLabels.KeyOf(groupBy, new BudgetLineKey(line.AccountId, line.CostCenterId, line.ProjectId), line.Period);
            if (!groups.TryGetValue(key, out var group))
            {
                group = new BudgetVarianceAmounts();
                groups.Add(key, group);
            }

            group.Left += line.VersionId == baseId ? line.Amount : 0m;
            group.Right += line.VersionId == scenarioId ? line.Amount : 0m;
        }

        var names = await labels.OfAsync(groupBy, groups.Keys, cancellationToken).ConfigureAwait(false);
        var rows = groups.Select(pair =>
        {
            var name = names.GetValueOrDefault(pair.Key);
            var delta = pair.Value.Right - pair.Value.Left;
            return new BudgetCompareRowDto(
                pair.Key,
                string.IsNullOrEmpty(name?.Code) ? null : name.Code,
                name?.Name ?? string.Empty,
                BudgetNumbers.Amount(pair.Value.Left),
                BudgetNumbers.Amount(pair.Value.Right),
                BudgetNumbers.Amount(delta),
                BudgetVarianceMath.Percent(delta, pair.Value.Left));
        });
        var ordered = string.Equals(groupBy, BudgetVarianceGroupings.Period, StringComparison.Ordinal)
            ? rows.OrderBy(r => int.Parse(r.Key, CultureInfo.InvariantCulture))
            : rows.OrderBy(r => r.Code + r.Label, StringComparer.Ordinal);
        var left = groups.Values.Sum(g => g.Left);
        var right = groups.Values.Sum(g => g.Right);
        var totals = new BudgetCompareTotalsDto(BudgetNumbers.Amount(left), BudgetNumbers.Amount(right), BudgetNumbers.Amount(right - left), BudgetVarianceMath.Percent(right - left, left));
        return new BudgetCompareDto(baseId, scenarioId, throughPeriod, groupBy, [.. ordered], totals);
    }
}
