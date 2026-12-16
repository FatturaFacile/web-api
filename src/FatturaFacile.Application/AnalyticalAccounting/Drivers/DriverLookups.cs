// <copyright file="DriverLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>The database checks of the driver forms. The repository only sees the drivers of the tenant that are not deleted.</summary>
/// <param name="drivers">The drivers.</param>
public sealed class DriverLookups(IRepository<AllocationDriver> drivers)
{
    /// <summary>Tells whether another driver already has the code.</summary>
    /// <param name="code">The code.</param>
    /// <param name="exceptId">The driver being changed, which may keep its own code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the code is taken.</returns>
    public Task<bool> CodeTakenAsync(string code, Guid? exceptId, CancellationToken cancellationToken) =>
        drivers.AnyAsync(d => d.Code == code && (exceptId == null || d.Id != exceptId), cancellationToken);
}
