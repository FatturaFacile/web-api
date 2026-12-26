// <copyright file="LiquidityRunReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Forecasting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Finds stored liquidity runs.</summary>
/// <param name="runs">The runs.</param>
/// <param name="executor">The query executor.</param>
public sealed class LiquidityRunReader(IRepository<LiquidityForecastRun> runs, IQueryExecutor executor)
{
    /// <summary>Reads the latest run that matches.</summary>
    /// <param name="runId">A run, or any.</param>
    /// <param name="horizonDays">A horizon, or any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run, or <see langword="null"/> when there is none.</returns>
    public async Task<LiquidityForecastRun?> LatestAsync(Guid? runId, int? horizonDays, CancellationToken cancellationToken)
    {
        var query = runs.Query();
        if (runId is { } id)
        {
            query = query.Where(r => r.Id == id);
        }

        if (horizonDays is { } horizon)
        {
            query = query.Where(r => r.HorizonDays == horizon);
        }

        var found = await executor.ToListAsync(query.OrderByDescending(r => r.GeneratedAt).ThenByDescending(r => r.Id).Take(1), cancellationToken).ConfigureAwait(false);
        return found.Count == 0 ? null : found[0];
    }
}
