// <copyright file="WbsBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.ProjectManagement.Tasks;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>The loaded WBS of an open project and the changes common to the node commands.</summary>
/// <param name="access">The access rules.</param>
/// <param name="projects">The project book.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="dependencies">The links.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="tenants">The tenant.</param>
public sealed class WbsBook(
    PrjAccess access,
    ProjectBook projects,
    IRepository<PrjWbsNode> nodes,
    IRepository<PrjWbsDependency> dependencies,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenants)
{
    /// <summary>Loads an open project the caller manages with its whole WBS.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tree.</returns>
    public async Task<WbsTree> OpenAsync(Guid projectId, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(projectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        TaskBook.EnsureOpen(project);
        var found = await nodes.ListAsync(n => n.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        var links = await dependencies.ListAsync(d => d.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        return new WbsTree(project, [.. found.OrderBy(n => n.SortOrder).ThenBy(n => n.WbsCode, StringComparer.Ordinal)], links);
    }

    /// <summary>Recomputes codes, schedule and roll-up of the loaded tree and marks the nodes as changed.</summary>
    /// <param name="tree">The tree.</param>
    /// <param name="links">The links that remain.</param>
    /// <returns>The number of leaves whose start moved.</returns>
    public int Reschedule(WbsTree tree, IReadOnlyList<PrjWbsDependency> links)
    {
        ArgumentNullException.ThrowIfNull(tree);
        var all = tree.Nodes.ToList();
        var leaves = WbsOutline.Leaves(all).Select(n => (Node: n, Start: n.StartDate)).ToList();
        WbsScheduler.Refresh(tree.Project, all, links);
        all.ForEach(nodes.Update);
        return leaves.Count(x => x.Node.StartDate != x.Start);
    }

    /// <summary>Refuses a responsible person who is not a member of the company.</summary>
    /// <param name="fields">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The person is not a member.</exception>
    public Task CheckAssigneeAsync(WbsNodeFields fields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(fields);
        return VerifyAssigneeAsync(fields, cancellationToken);
    }

    private async Task VerifyAssigneeAsync(WbsNodeFields fields, CancellationToken cancellationToken)
    {
        if (fields.AssignedUserId.Value is { } user
            && (tenants.TenantId is not { } tenantId
                || !await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == user, cancellationToken).ConfigureAwait(false)))
        {
            throw PrjErrors.WbsAssigneeNotMember();
        }
    }
}
