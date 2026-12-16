// <copyright file="ControllingLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Controlling.Common;

/// <summary>The database checks of the controlling forms: the rows they point at and the codes they take. The repositories only see the rows of the tenant.</summary>
/// <param name="centers">The cost centers.</param>
/// <param name="jobs">The jobs.</param>
/// <param name="contacts">The contacts.</param>
public sealed class ControllingLookups(IRepository<ControllingCostCenter> centers, IRepository<ControllingJob> jobs, IRepository<Contact> contacts)
{
    /// <summary>Tells whether a cost center of the tenant exists (a deleted one does not).</summary>
    /// <param name="id">The cost center.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the cost center exists.</returns>
    public Task<bool> CenterExistsAsync(Guid id, CancellationToken cancellationToken) =>
        centers.AnyAsync(c => c.Id == id, cancellationToken);

    /// <summary>Tells whether another cost center already has the code.</summary>
    /// <param name="code">The code.</param>
    /// <param name="exceptId">The cost center being changed, which may keep its own code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the code is taken.</returns>
    public Task<bool> CenterCodeTakenAsync(string code, Guid? exceptId, CancellationToken cancellationToken) =>
        centers.AnyAsync(c => c.Code == code && (exceptId == null || c.Id != exceptId), cancellationToken);

    /// <summary>Tells whether a job of the tenant exists (a deleted one does not).</summary>
    /// <param name="id">The job.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the job exists.</returns>
    public Task<bool> JobExistsAsync(Guid id, CancellationToken cancellationToken) =>
        jobs.AnyAsync(j => j.Id == id, cancellationToken);

    /// <summary>Tells whether another job already has the code.</summary>
    /// <param name="code">The code.</param>
    /// <param name="exceptId">The job being changed, which may keep its own code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the code is taken.</returns>
    public Task<bool> JobCodeTakenAsync(string code, Guid? exceptId, CancellationToken cancellationToken) =>
        jobs.AnyAsync(j => j.Code == code && (exceptId == null || j.Id != exceptId), cancellationToken);

    /// <summary>Tells whether a contact of the tenant exists.</summary>
    /// <param name="id">The contact.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the contact exists.</returns>
    public Task<bool> ContactExistsAsync(Guid id, CancellationToken cancellationToken) =>
        contacts.AnyAsync(c => c.Id == id, cancellationToken);
}
