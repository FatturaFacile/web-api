// <copyright file="ClmIndexationService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Applies the price indexation of a contract (Laravel "IndexationCalculator"): the Swiss consumer price index (CH_LIK) and the
/// Italian ISTAT FOI index, read from the price index rates of the company.
/// </summary>
/// <param name="rates">The price index rates.</param>
public sealed class ClmIndexationService(IRepository<PriceIndexRate> rates)
{
    private const int Scale = 4;
    private const decimal Hundred = 100m;

    /// <summary>Applies a percentage to a value.</summary>
    /// <param name="currentValue">The value before the indexation.</param>
    /// <param name="rule">The indexation rule, see <see cref="ClmIndexationRules"/>.</param>
    /// <param name="percentage">The percentage, or null.</param>
    /// <returns>The old value, the new value and the applied percentage; nothing changes without a rule or a percentage.</returns>
    public static ClmIndexationResult Apply(decimal currentValue, string rule, decimal? percentage)
    {
        var old = Math.Round(currentValue, Scale, MidpointRounding.AwayFromZero);
        if (string.Equals(rule, ClmIndexationRules.None, StringComparison.Ordinal) || percentage is not { } applied || applied == 0m)
        {
            return new ClmIndexationResult(old, old, 0m);
        }

        var appliedRounded = Math.Round(applied, Scale, MidpointRounding.AwayFromZero);
        return new ClmIndexationResult(old, Math.Round(old * (1m + (appliedRounded / Hundred)), Scale, MidpointRounding.AwayFromZero), appliedRounded);
    }

    /// <summary>Reads the change of the latest published index against the one before it.</summary>
    /// <param name="rule">The indexation rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The change in percent, or null without a rule or without two published rates.</returns>
    public async Task<decimal?> LatestPublishedPercentageAsync(string rule, CancellationToken cancellationToken)
    {
        if (string.Equals(rule, ClmIndexationRules.None, StringComparison.Ordinal))
        {
            return null;
        }

        var type = string.Equals(rule, ClmIndexationRules.SwissLik, StringComparison.Ordinal) ? PriceIndexTypes.SwissIpc : PriceIndexTypes.IstatFoi;
        var latest = (await rates.ListAsync(r => r.IndexType == type, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(r => r.Period, StringComparer.Ordinal)
            .Take(2)
            .ToList();
        return latest.Count == 2 && latest[1].IndexValue > 0m
            ? Math.Round((latest[0].IndexValue - latest[1].IndexValue) / latest[1].IndexValue * Hundred, Scale, MidpointRounding.AwayFromZero)
            : null;
    }
}
