// <copyright file="DerivationCenters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AnalyticalAccounting.Derivation;

/// <summary>Reads the master defaults of the centers of the tenant for the derivation.</summary>
public static class DerivationCenters
{
    /// <summary>Gets the defaults of every center, by center.</summary>
    /// <param name="centers">The centers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The defaults.</returns>
    public static Task<IReadOnlyDictionary<Guid, CenterDefaults>> DefaultsAsync(IRepository<AnalyticalCenter> centers, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(centers);
        return DefaultsCoreAsync(centers, cancellationToken);
    }

    /// <summary>Gets the defaults of the given centers, by center.</summary>
    /// <param name="all">The centers.</param>
    /// <returns>The defaults.</returns>
    public static IReadOnlyDictionary<Guid, CenterDefaults> Defaults(IEnumerable<AnalyticalCenter> all)
    {
        ArgumentNullException.ThrowIfNull(all);
        return all.ToDictionary(c => c.Id, c => new CenterDefaults(c.DefaultProfitCenterId, c.DefaultProjectId, c.DefaultProductLineId, c.DefaultCostElementType));
    }

    private static async Task<IReadOnlyDictionary<Guid, CenterDefaults>> DefaultsCoreAsync(IRepository<AnalyticalCenter> centers, CancellationToken cancellationToken)
    {
        var all = await centers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return Defaults(all);
    }
}
