// <copyright file="ActivityPoolReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Common;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>Checks what an activity pool points to and that its code is free.</summary>
/// <param name="pools">The pools.</param>
/// <param name="centers">The centers.</param>
/// <param name="drivers">The drivers.</param>
public sealed class ActivityPoolReferences(
    IRepository<AbcActivityPool> pools, IRepository<IndustrialCostCenter> centers, IRepository<CostAllocationDriver> drivers)
{
    /// <summary>Checks a pool before it is saved.</summary>
    /// <param name="pool">The pool.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task EnsureAsync(AbcActivityPool pool, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(pool);
        return CheckAsync(pool, cancellationToken);
    }

    private async Task CheckAsync(AbcActivityPool pool, CancellationToken cancellationToken)
    {
        var id = pool.Id;
        var code = pool.Code;
        if (await pools.AnyAsync(p => p.Code == code && p.Id != id, cancellationToken).ConfigureAwait(false))
        {
            throw IndustrialCostingErrors.PoolCodeTaken();
        }

        if (pool.CostCenterId is { } center && !await centers.AnyAsync(c => c.Id == center, cancellationToken).ConfigureAwait(false))
        {
            throw IndustrialCostingErrors.PoolCenterMissing();
        }

        if (pool.DriverId is { } driver && !await drivers.AnyAsync(d => d.Id == driver, cancellationToken).ConfigureAwait(false))
        {
            throw IndustrialCostingErrors.PoolDriverMissing();
        }
    }
}
