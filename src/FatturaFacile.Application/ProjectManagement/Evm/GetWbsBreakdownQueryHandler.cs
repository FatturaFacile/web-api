// <copyright file="GetWbsBreakdownQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Handles <see cref="GetWbsBreakdownQuery"/>: the WBS tree with the figures of the latest snapshot, the project as root.</summary>
/// <param name="projects">The projects.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="tasks">The tasks.</param>
public sealed class GetWbsBreakdownQueryHandler(ProjectBook projects, IRepository<PrjFinancialSnapshot> snapshots, IRepository<PrjTask> tasks)
    : IRequestHandler<GetWbsBreakdownQuery, IReadOnlyDictionary<string, object?>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, object?>> Handle(GetWbsBreakdownQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<Dictionary<string, object?>> Build(Guid? parent, IReadOnlyList<PrjTask> all, IReadOnlyDictionary<Guid, PrjFinancialSnapshot> byNode)
    {
        var rows = new List<Dictionary<string, object?>>();
        foreach (var task in all.Where(t => t.ParentTaskId == parent))
        {
            var row = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["wbs_node_id"] = task.Id,
                ["wbs_code"] = task.WbsCode ?? task.TaskNumber,
                ["title"] = task.Title,
            };
            foreach (var (key, value) in SnapshotRows.Of(byNode.GetValueOrDefault(task.Id)))
            {
                row[key] = value;
            }

            row["children"] = Build(task.Id, all, byNode);
            rows.Add(row);
        }

        return rows;
    }

    private async Task<IReadOnlyDictionary<string, object?>> HandleCoreAsync(GetWbsBreakdownQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var root = (await snapshots.ListAsync(s => s.ProjectId == project.Id && s.WbsNodeId == null, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(s => s.SnapshotDate).FirstOrDefault();
        var byNode = new Dictionary<Guid, PrjFinancialSnapshot>();
        if (root is not null)
        {
            var nodes = await snapshots.ListAsync(s => s.ProjectId == project.Id && s.SnapshotDate == root.SnapshotDate && s.WbsNodeId != null, cancellationToken).ConfigureAwait(false);
            foreach (var node in nodes)
            {
                byNode[node.WbsNodeId!.Value] = node;
            }
        }

        var all = (await tasks.ListAsync(t => t.ProjectId == project.Id, cancellationToken).ConfigureAwait(false)).OrderBy(t => t.SortOrder).ToList();
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["project_id"] = project.Id,
            ["currency"] = root?.CurrencyCode ?? project.Currency,
            ["snapshot_date"] = root?.SnapshotDate.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            ["project"] = SnapshotRows.Of(root),
            ["reconciliation"] = root?.Reconciliation is { } json ? System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(json) : null,
            ["nodes"] = Build(parent: null, all, byNode),
        };
    }
}
