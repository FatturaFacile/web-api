// <copyright file="ConsolidatedRunPeriods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Runs;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AnalyticalAccounting.Common;

/// <summary>A period with a consolidated apportionment run is locked against manual adjustments (Laravel "AnalyticalPostingService::periodConsolidated").</summary>
/// <param name="runs">The runs.</param>
public sealed class ConsolidatedRunPeriods(IRepository<ApportionmentRun> runs) : IConsolidatedPeriodSource
{
    /// <inheritdoc/>
    public Task<bool> IsConsolidatedAsync(string periodKey, CancellationToken cancellationToken) =>
        runs.AnyAsync(r => r.PeriodKey == periodKey && r.Status == ApportionmentRunStatuses.Consolidated, cancellationToken);
}
