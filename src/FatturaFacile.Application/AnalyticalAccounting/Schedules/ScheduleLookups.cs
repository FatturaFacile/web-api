// <copyright file="ScheduleLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AnalyticalAccounting.Schedules;

/// <summary>The database checks of the schedule and run forms. The repositories only see the rows of the tenant that are not deleted.</summary>
/// <param name="schedules">The schedules.</param>
/// <param name="drivers">The allocation drivers.</param>
public sealed class ScheduleLookups(IRepository<ApportionmentSchedule> schedules, IRepository<AllocationDriver> drivers)
{
    /// <summary>Tells whether another schedule already has the name.</summary>
    /// <param name="name">The name.</param>
    /// <param name="exceptId">The schedule being changed, which may keep its own name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the name is taken.</returns>
    public Task<bool> NameTakenAsync(string name, Guid? exceptId, CancellationToken cancellationToken) =>
        schedules.AnyAsync(s => s.Name == name && (exceptId == null || s.Id != exceptId), cancellationToken);

    /// <summary>Tells whether a schedule of the tenant exists.</summary>
    /// <param name="id">The schedule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the schedule exists.</returns>
    public Task<bool> ScheduleExistsAsync(Guid id, CancellationToken cancellationToken) =>
        schedules.AnyAsync(s => s.Id == id, cancellationToken);

    /// <summary>Tells whether an allocation driver of the tenant exists.</summary>
    /// <param name="id">The driver.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the driver exists.</returns>
    public Task<bool> DriverExistsAsync(Guid id, CancellationToken cancellationToken) =>
        drivers.AnyAsync(d => d.Id == id, cancellationToken);
}
