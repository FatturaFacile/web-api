// <copyright file="PflSchedule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Reads the plan of a project and keeps its calculated values up to date.</summary>
/// <param name="projects">The projects.</param>
/// <param name="nodes">The WBS nodes.</param>
/// <param name="dependencies">The links between nodes.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PflSchedule(
    IRepository<PflProject> projects,
    IRepository<PflWbsNode> nodes,
    IRepository<PflDependency> dependencies,
    IUnitOfWork unitOfWork)
{
    /// <summary>Loads the WBS nodes of a project.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The nodes.</returns>
    public Task<IReadOnlyList<PflWbsNode>> NodesAsync(Guid projectId, CancellationToken cancellationToken) =>
        nodes.ListAsync(n => n.ProjectId == projectId, cancellationToken);

    /// <summary>Loads a node, which must belong to the project.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="nodeId">The node.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The stored node.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The node is not part of the project.</exception>
    public async Task<PflWbsNode> RequireNodeAsync(Guid projectId, Guid nodeId, CancellationToken cancellationToken)
    {
        var node = await nodes.GetByIdAsync(nodeId, cancellationToken).ConfigureAwait(false);
        return node?.ProjectId == projectId ? node : throw PflErrors.NodeNotFound();
    }

    /// <summary>Loads a link, which must belong to the project.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="dependencyId">The link.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The stored link.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The link is not part of the project.</exception>
    public async Task<PflDependency> RequireDependencyAsync(Guid projectId, Guid dependencyId, CancellationToken cancellationToken)
    {
        var link = await dependencies.GetByIdAsync(dependencyId, cancellationToken).ConfigureAwait(false);
        return link?.ProjectId == projectId ? link : throw PflErrors.DependencyNotFound();
    }

    /// <summary>
    /// Saves the pending changes, then recalculates the plan from what is stored. A cycle between the links is
    /// refused, which rolls the surrounding transaction back.
    /// </summary>
    /// <param name="project">The project.</param>
    /// <param name="rollup">Whether codes, sums and progress are rolled up.</param>
    /// <param name="criticalPath">Whether the critical path is recalculated.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The recalculated nodes.</returns>
    public Task<IReadOnlyList<PflWbsNode>> RefreshAsync(PflProject project, bool rollup, bool criticalPath, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        return RefreshCoreAsync(project, rollup, criticalPath, cancellationToken);
    }

    private async Task<IReadOnlyList<PflWbsNode>> RefreshCoreAsync(PflProject project, bool rollup, bool criticalPath, CancellationToken cancellationToken)
    {
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var found = await NodesAsync(project.Id, cancellationToken).ConfigureAwait(false);
        if (rollup)
        {
            PflRollup.Recalculate(project, found);
            projects.Update(project);
        }

        if (criticalPath)
        {
            var links = await dependencies.ListAsync(d => d.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
            PflCriticalPath.Recalculate(found, links);
        }

        foreach (var node in found)
        {
            nodes.Update(node);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return found;
    }
}
