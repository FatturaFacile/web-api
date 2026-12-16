// <copyright file="RunAllocationCenterUsage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AnalyticalAccounting.Common;

/// <summary>A center that sent or received in an allocation of an apportionment run is in use (Laravel "CenterService::isReferencedByPostings").</summary>
/// <param name="allocations">The allocations of the runs.</param>
public sealed class RunAllocationCenterUsage(IRepository<ApportionmentRunAllocation> allocations) : ICenterUsageSource
{
    /// <inheritdoc/>
    public Task<bool> IsUsedAsync(Guid centerId, CancellationToken cancellationToken) =>
        allocations.AnyAsync(a => a.SourceCenterId == centerId || a.TargetCenterId == centerId, cancellationToken);
}
