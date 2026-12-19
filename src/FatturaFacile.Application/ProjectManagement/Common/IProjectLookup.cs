// <copyright file="IProjectLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Common;

/// <summary>
/// The read-only port other modules use to check and describe the project they reference. Only the projects of the
/// current company are visible, so a project of another company reads as missing.
/// </summary>
public interface IProjectLookup
{
    /// <summary>Tells whether a project of the company exists.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether the project exists.</returns>
    public Task<bool> ExistsAsync(Guid projectId, CancellationToken cancellationToken);

    /// <summary>Reads the number and name of the projects.</summary>
    /// <param name="projectIds">The projects.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The labels of the projects that exist, by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, ProjectLabel>> LabelsAsync(IEnumerable<Guid> projectIds, CancellationToken cancellationToken);

    /// <summary>Resolves project numbers.</summary>
    /// <param name="numbers">The project numbers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifiers of the projects found, by number.</returns>
    public Task<IReadOnlyDictionary<string, Guid>> IdsByNumberAsync(IEnumerable<string> numbers, CancellationToken cancellationToken);
}
