// <copyright file="ConsolidatedPeriods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Common;

/// <summary>Asks every <see cref="IConsolidatedPeriodSource"/> whether a period is consolidated.</summary>
/// <param name="sources">The sources.</param>
public sealed class ConsolidatedPeriods(IEnumerable<IConsolidatedPeriodSource> sources)
{
    /// <summary>Tells whether any source reports the period as consolidated.</summary>
    /// <param name="periodKey">The period, as "yyyy-MM".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the period is consolidated.</returns>
    public async Task<bool> IsConsolidatedAsync(string periodKey, CancellationToken cancellationToken)
    {
        foreach (var source in sources)
        {
            if (await source.IsConsolidatedAsync(periodKey, cancellationToken).ConfigureAwait(false))
            {
                return true;
            }
        }

        return false;
    }
}
