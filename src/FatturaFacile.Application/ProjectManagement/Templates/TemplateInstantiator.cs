// <copyright file="TemplateInstantiator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Wbs;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Templates;

/// <summary>Builds the WBS of a new project from a template.</summary>
/// <param name="nodes">The nodes.</param>
/// <param name="dependencies">The links.</param>
public sealed class TemplateInstantiator(IRepository<PrjWbsNode> nodes, IRepository<PrjWbsDependency> dependencies)
{
    /// <summary>Adds the nodes and links and schedules them.</summary>
    /// <param name="project">The new project.</param>
    /// <param name="structure">The structure.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AddAsync(PrjProject project, TemplateStructure structure, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(structure);
        return BuildAsync(project, structure, cancellationToken);
    }

    private static void Build(PrjProject project, IReadOnlyList<TemplateNode> level, Guid? parentId, List<PrjWbsNode> built, Dictionary<string, Guid> refs)
    {
        var order = 0;
        foreach (var item in level)
        {
            var parent = item.Children is { Count: > 0 };
            var node = new PrjWbsNode
            {
                ProjectId = project.Id,
                ParentNodeId = parentId,
                Title = item.Title!,
                NodeType = item.NodeType ?? (parent ? "phase" : "work_package"),
                RequiredRole = item.RequiredRole,
                SortOrder = ++order,
            };
            if (!parent)
            {
                var start = project.PlannedStartDate.AddDays(item.StartOffsetDays ?? 0);
                node.StartDate = start;
                node.EndDate = start.AddDays(TemplateStructures.Span(item));
                node.PlannedHours = string.Equals(node.NodeType, PrjVocabulary.WbsMilestone, StringComparison.Ordinal) ? 0m : item.PlannedHours ?? 0m;
                node.PlannedCost = item.PlannedCost ?? 0m;
                node.PlannedRevenue = item.PlannedRevenue ?? 0m;
                if (item.Ref is { } key)
                {
                    refs[key] = node.Id;
                }
            }

            node.AssignCompany(project.CompanyId);
            built.Add(node);
            if (parent)
            {
                Build(project, item.Children!, node.Id, built, refs);
            }
        }
    }

    private async Task BuildAsync(PrjProject project, TemplateStructure structure, CancellationToken cancellationToken)
    {
        var built = new List<PrjWbsNode>();
        var refs = new Dictionary<string, Guid>(StringComparer.Ordinal);
        Build(project, structure.Nodes!, parentId: null, built, refs);
        var links = (structure.Dependencies ?? [])
            .Select(item =>
            {
                var link = new PrjWbsDependency
                {
                    ProjectId = project.Id,
                    PredecessorNodeId = refs[item.Predecessor!],
                    SuccessorNodeId = refs[item.Successor!],
                    DependencyType = item.Type ?? "FS",
                    LagDays = item.LagDays ?? 0,
                };
                link.AssignCompany(project.CompanyId);
                return link;
            })
            .ToList();
        WbsScheduler.Refresh(project, built, links);
        foreach (var node in built)
        {
            await nodes.AddAsync(node, cancellationToken).ConfigureAwait(false);
        }

        foreach (var link in links)
        {
            await dependencies.AddAsync(link, cancellationToken).ConfigureAwait(false);
        }
    }
}
