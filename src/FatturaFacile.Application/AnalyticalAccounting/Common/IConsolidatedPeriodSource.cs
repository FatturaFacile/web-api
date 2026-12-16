// <copyright file="IConsolidatedPeriodSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Common;

/// <summary>
/// A place that knows which periods are consolidated: a month whose apportionment run is consolidated accepts no more manual
/// adjustments (Laravel "AnalyticalPostingService::periodConsolidated"). The apportionment runs arrive with the later slice of the
/// module, which registers its own source.
/// </summary>
public interface IConsolidatedPeriodSource
{
    /// <summary>Tells whether the period is consolidated.</summary>
    /// <param name="periodKey">The period, as "yyyy-MM".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the period is consolidated.</returns>
    public Task<bool> IsConsolidatedAsync(string periodKey, CancellationToken cancellationToken);
}
