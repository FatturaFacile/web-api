// <copyright file="BaselineSnapshots.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.ProjectManagement.Wbs;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Baselines;

/// <summary>Takes, writes and reads the snapshot of a WBS.</summary>
public static class BaselineSnapshots
{
    /// <summary>Takes the current state of the WBS.</summary>
    /// <param name="nodes">The nodes.</param>
    /// <returns>The nodes in WBS order.</returns>
    public static IReadOnlyList<BaselineNode> TakeNodes(IReadOnlyList<PrjWbsNode> nodes) =>
        [.. WbsOutline.Walk(nodes).Select(row => Freeze(row.Node))];

    /// <summary>Takes the figures of the project; amounts are the sums of the top level nodes.</summary>
    /// <param name="project">The project.</param>
    /// <param name="nodes">The nodes.</param>
    /// <returns>The figures.</returns>
    public static BaselineProject TakeProject(PrjProject project, IReadOnlyList<BaselineNode> nodes)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(nodes);
        var roots = nodes.Where(n => n.ParentNodeId is null).ToList();
        return new BaselineProject
        {
            PlannedStartDate = project.PlannedStartDate,
            PlannedEndDate = project.PlannedEndDate,
            FinishDate = nodes.Max(n => n.EndDate),
            PlannedHours = roots.Sum(n => n.PlannedHours),
            PlannedCost = roots.Sum(n => n.PlannedCost),
            PlannedRevenue = roots.Sum(n => n.PlannedRevenue),
            PercentComplete = project.ProgressPercentage,
        };
    }

    /// <summary>Serializes a snapshot.</summary>
    /// <param name="snapshot">The snapshot.</param>
    /// <returns>The JSON.</returns>
    public static string Write(BaselineSnapshot snapshot) => JsonSerializer.Serialize(snapshot);

    /// <summary>Reads a stored snapshot.</summary>
    /// <param name="json">The JSON.</param>
    /// <returns>The snapshot.</returns>
    public static BaselineSnapshot Read(string json) => JsonSerializer.Deserialize<BaselineSnapshot>(json)!;

    /// <summary>Describes a stored baseline.</summary>
    /// <param name="baseline">The baseline.</param>
    /// <returns>The description.</returns>
    public static WbsBaselineDto Describe(PrjWbsBaseline baseline)
    {
        ArgumentNullException.ThrowIfNull(baseline);
        var snapshot = Read(baseline.Snapshot);
        return new WbsBaselineDto
        {
            Id = baseline.Id,
            ProjectId = baseline.ProjectId,
            BaselineNumber = baseline.BaselineNumber,
            Name = baseline.Name,
            CapturedAt = baseline.CapturedAt,
            CapturedBy = baseline.CapturedBy,
            NodeCount = snapshot.Nodes.Count,
            Project = snapshot.Project,
        };
    }

    private static BaselineNode Freeze(PrjWbsNode node) => new()
    {
        Id = node.Id,
        ParentNodeId = node.ParentNodeId,
        WbsCode = node.WbsCode,
        Title = node.Title,
        NodeType = node.NodeType,
        StartDate = node.StartDate,
        EndDate = node.EndDate,
        PlannedHours = node.PlannedHours,
        PlannedCost = node.PlannedCost,
        PlannedRevenue = node.PlannedRevenue,
        PercentComplete = node.PercentComplete,
    };
}
