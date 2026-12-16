// <copyright file="CenterUsage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Common;

/// <summary>Asks every <see cref="ICenterUsageSource"/> whether a center is still referenced.</summary>
/// <param name="sources">The sources.</param>
public sealed class CenterUsage(IEnumerable<ICenterUsageSource> sources)
{
    /// <summary>Tells whether any source references the center.</summary>
    /// <param name="centerId">The center.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the center is referenced.</returns>
    public async Task<bool> IsUsedAsync(Guid centerId, CancellationToken cancellationToken)
    {
        foreach (var source in sources)
        {
            if (await source.IsUsedAsync(centerId, cancellationToken).ConfigureAwait(false))
            {
                return true;
            }
        }

        return false;
    }
}
