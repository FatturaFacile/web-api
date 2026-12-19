// <copyright file="ProjectLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Common;

/// <summary>The <see cref="IProjectLookup"/> over the project repository (tenant and company filtered).</summary>
/// <param name="projects">The projects.</param>
public sealed class ProjectLookup(IRepository<PrjProject> projects) : IProjectLookup
{
    /// <inheritdoc/>
    public Task<bool> ExistsAsync(Guid projectId, CancellationToken cancellationToken) =>
        projects.AnyAsync(p => p.Id == projectId, cancellationToken);

    /// <inheritdoc/>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S4457:Parameter validation in \"async\"/\"await\" methods should be done in non-async methods", Justification = "Awaited inline.")]
    public async Task<IReadOnlyDictionary<Guid, ProjectLabel>> LabelsAsync(IEnumerable<Guid> projectIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(projectIds);
        Guid[] ids = [.. projectIds.Distinct()];
        if (ids.Length == 0)
        {
            return new Dictionary<Guid, ProjectLabel>();
        }

        var found = await projects.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false);
        return found.ToDictionary(p => p.Id, p => new ProjectLabel(p.ProjectNumber, p.Name));
    }

    /// <inheritdoc/>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S4457:Parameter validation in \"async\"/\"await\" methods should be done in non-async methods", Justification = "Awaited inline.")]
    public async Task<IReadOnlyDictionary<string, Guid>> IdsByNumberAsync(IEnumerable<string> numbers, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(numbers);
        string[] wanted = [.. numbers.Distinct(StringComparer.Ordinal)];
        var map = new Dictionary<string, Guid>(StringComparer.Ordinal);
        if (wanted.Length == 0)
        {
            return map;
        }

        foreach (var project in await projects.ListAsync(p => wanted.Contains(p.ProjectNumber), cancellationToken).ConfigureAwait(false))
        {
            _ = map.TryAdd(project.ProjectNumber, project.Id);
        }

        return map;
    }
}
