// <copyright file="CenterLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AnalyticalAccounting.Common;

/// <summary>The database checks of the forms: the centers they point at and the codes they take. The repository only sees the centers of the tenant.</summary>
/// <param name="centers">The centers.</param>
/// <param name="projects">The projects.</param>
public sealed class CenterLookups(IRepository<AnalyticalCenter> centers, IProjectLookup projects)
{
    /// <summary>Tells whether a center of the tenant exists (a deleted one does not).</summary>
    /// <param name="id">The center.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the center exists.</returns>
    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken) =>
        centers.AnyAsync(c => c.Id == id, cancellationToken);

    /// <summary>Tells whether a project of the company exists.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the project exists.</returns>
    public Task<bool> ProjectExistsAsync(Guid id, CancellationToken cancellationToken) =>
        projects.ExistsAsync(id, cancellationToken);

    /// <summary>Tells whether another center already has the code.</summary>
    /// <param name="code">The code.</param>
    /// <param name="exceptId">The center being changed, which may keep its own code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the code is taken.</returns>
    public Task<bool> CodeTakenAsync(string code, Guid? exceptId, CancellationToken cancellationToken) =>
        centers.AnyAsync(c => c.Code == code && (exceptId == null || c.Id != exceptId), cancellationToken);
}
