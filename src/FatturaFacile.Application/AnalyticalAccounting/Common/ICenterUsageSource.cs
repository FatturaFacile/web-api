// <copyright file="ICenterUsageSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Common;

/// <summary>
/// A place that keeps a reference to a center (analytical postings, apportionment runs, apportionment schedules): a center that any
/// source reports as used is deactivated instead of deleted, as the Laravel "CenterService::delete" does. The tables of the sources
/// arrive with the later slices of the module, which register their own source.
/// </summary>
public interface ICenterUsageSource
{
    /// <summary>Tells whether the center is referenced.</summary>
    /// <param name="centerId">The center.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when something still points at the center.</returns>
    public Task<bool> IsUsedAsync(Guid centerId, CancellationToken cancellationToken);
}
