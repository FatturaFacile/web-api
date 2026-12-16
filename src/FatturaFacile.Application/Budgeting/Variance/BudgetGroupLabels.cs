// <copyright file="BudgetGroupLabels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Budgeting.Lines;

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>Keys and names of the groups of a report.</summary>
/// <param name="dimensions">The dimensions.</param>
public sealed class BudgetGroupLabels(BudgetDimensions dimensions)
{
    /// <summary>The key of a combination in a grouping.</summary>
    /// <param name="groupBy">The grouping.</param>
    /// <param name="key">The combination.</param>
    /// <param name="period">The fiscal period.</param>
    /// <returns>The group key.</returns>
    public static string KeyOf(string groupBy, BudgetLineKey key, int period)
    {
        ArgumentNullException.ThrowIfNull(key);
        return groupBy switch
        {
            BudgetVarianceGroupings.CostCenter => key.CostCenterId?.ToString() ?? string.Empty,
            BudgetVarianceGroupings.Project => key.ProjectId?.ToString() ?? string.Empty,
            BudgetVarianceGroupings.Period => period.ToString(CultureInfo.InvariantCulture),
            _ => key.AccountId.ToString(),
        };
    }

    /// <summary>The names of the groups; periods have none, and projects are not a table yet.</summary>
    /// <param name="groupBy">The grouping.</param>
    /// <param name="keys">The group keys.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The names by group key.</returns>
    public Task<IReadOnlyDictionary<string, BudgetDimension>> OfAsync(string groupBy, IReadOnlyCollection<string> keys, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(keys);
        return OfCoreAsync(groupBy, keys, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<string, BudgetDimension>> OfCoreAsync(string groupBy, IReadOnlyCollection<string> keys, CancellationToken cancellationToken)
    {
        if (string.Equals(groupBy, BudgetVarianceGroupings.Period, StringComparison.Ordinal))
        {
            return keys.ToDictionary(k => k, k => new BudgetDimension(string.Empty, k), StringComparer.Ordinal);
        }

        if (string.Equals(groupBy, BudgetVarianceGroupings.Project, StringComparison.Ordinal))
        {
            return new Dictionary<string, BudgetDimension>(StringComparer.Ordinal);
        }

        Guid[] ids = [.. keys.Where(k => k.Length > 0).Select(k => Guid.Parse(k, CultureInfo.InvariantCulture))];
        var found = groupBy switch
        {
            BudgetVarianceGroupings.CostCenter => await dimensions.CostCentersAsync(ids, cancellationToken).ConfigureAwait(false),
            _ => await dimensions.AccountsAsync(ids, cancellationToken).ConfigureAwait(false),
        };
        return found.ToDictionary(p => p.Key.ToString(), p => p.Value, StringComparer.Ordinal);
    }
}
