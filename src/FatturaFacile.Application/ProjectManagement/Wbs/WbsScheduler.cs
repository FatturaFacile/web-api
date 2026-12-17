// <copyright file="WbsScheduler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.Projects;
using FatturaFacile.Domain.Entities;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>
/// Renumbers a WBS tree and recomputes its working-day critical path and roll-up. Works on the loaded nodes; the caller
/// stores them. The engines of the offline planner do the math on transient copies.
/// </summary>
public static class WbsScheduler
{
    /// <summary>Recomputes codes, schedule, roll-up and the progress of the project.</summary>
    /// <param name="project">The project.</param>
    /// <param name="nodes">All nodes of the project.</param>
    /// <param name="links">All links of the project.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The links contain a cycle.</exception>
    public static void Refresh(PrjProject project, IReadOnlyList<PrjWbsNode> nodes, IReadOnlyList<PrjWbsDependency> links)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(nodes);
        ArgumentNullException.ThrowIfNull(links);
        if (nodes.Count == 0)
        {
            return;
        }

        Renumber(nodes);
        Schedule(project, nodes, links);
        RollUp(project, nodes);
    }

    private static void Renumber(IReadOnlyList<PrjWbsNode> nodes)
    {
        var copies = nodes.Select(Copy).ToList();
        WbsCodeGenerator.Renumber(copies);
        var byId = copies.ToDictionary(c => c.Id);
        foreach (var node in nodes)
        {
            node.WbsCode = byId[node.Id].WbsCode;
            node.SortOrder = byId[node.Id].SortOrder;
        }
    }

    private static void Schedule(PrjProject project, IReadOnlyList<PrjWbsNode> nodes, IReadOnlyList<PrjWbsDependency> links)
    {
        var holidays = project.NonWorkingDates is null ? [] : JsonSerializer.Deserialize<string[]>(project.NonWorkingDates) ?? [];
        var calendar = new WorkingDays(project.WorkingDaysMask, holidays.Select(d => DateOnly.TryParse(d, CultureInfo.InvariantCulture, out var date) ? date : default));
        var parents = nodes.Where(n => n.ParentNodeId.HasValue).Select(n => n.ParentNodeId!.Value).ToHashSet();
        var start = calendar.SnapForward(project.PlannedStartDate);
        var earliest = nodes.Where(n => !parents.Contains(n.Id) && n.StartDate < start).Min(n => n.StartDate);
        var origin = calendar.SnapForward(earliest ?? start);

        // The engine counts calendar days, so it runs on working-day indexes mapped back through the calendar afterwards.
        var copies = nodes.Select(Copy).ToList();
        foreach (var copy in copies.Where(c => !parents.Contains(c.Id)))
        {
            var span = copy.StartDate is { } from && copy.EndDate is { } to ? Math.Max(1, calendar.Offset(from, to.AddDays(1))) : 1;
            var index = Math.Max(0, calendar.Offset(origin, copy.StartDate ?? start));
            copy.StartDate = origin.AddDays(index);
            copy.EndDate = origin.AddDays(index + span - 1);
        }

        var edges = links
            .Select(d => new TaskDependency
            {
                PredecessorNodeId = d.PredecessorNodeId,
                SuccessorNodeId = d.SuccessorNodeId,
                DependencyType = Enum.Parse<DependencyType>(d.DependencyType),
                LagDays = d.LagDays,
            })
            .ToList();
        var result = CriticalPathEngine.Calculate(copies, edges, origin);
        if (result.HasCycle)
        {
            throw PrjErrors.WbsCycle();
        }

        DateOnly Real(DateOnly index) => calendar.AddDays(origin, index.DayNumber - origin.DayNumber);
        var schedules = result.Nodes.ToDictionary(n => n.NodeId);
        foreach (var node in nodes)
        {
            var found = schedules.GetValueOrDefault(node.Id);
            node.EarlyStart = found is null ? null : Real(found.EarlyStart);
            node.EarlyFinish = found is null ? null : Real(found.EarlyFinish);
            node.LateStart = found is null ? null : Real(found.LateStart);
            node.LateFinish = found is null ? null : Real(found.LateFinish);
            node.TotalFloatDays = found?.TotalFloatDays;
            node.FreeFloatDays = found?.FreeFloatDays;
            node.IsCritical = found?.IsCritical ?? false;
            if (project.AutoSchedule && !parents.Contains(node.Id) && node.StartDate is not null && node.StartDate != node.EarlyStart)
            {
                node.StartDate = node.EarlyStart;
                node.EndDate = node.EarlyFinish;
            }
        }
    }

    private static void RollUp(PrjProject project, IReadOnlyList<PrjWbsNode> nodes)
    {
        var copies = nodes.Select(Copy).ToList();
        var totals = new Project();
        WbsRollupCalculator.Apply(totals, copies);
        var parents = nodes.Where(n => n.ParentNodeId.HasValue).Select(n => n.ParentNodeId!.Value).ToHashSet();
        var byId = copies.ToDictionary(c => c.Id);
        foreach (var node in nodes.Where(n => parents.Contains(n.Id)))
        {
            var rolled = byId[node.Id];
            node.PlannedHours = rolled.PlannedHours;
            node.ActualHours = rolled.ActualHours;
            node.PlannedCost = rolled.PlannedCost;
            node.ActualCost = rolled.ActualCost;
            node.PlannedRevenue = rolled.PlannedRevenue;
            node.PercentComplete = rolled.PercentComplete;
            node.StartDate = rolled.StartDate;
            node.EndDate = rolled.EndDate;
        }

        project.ProgressPercentage = Math.Min(100m, totals.PercentComplete);
    }

    private static WbsNode Copy(PrjWbsNode node) => new()
    {
        Id = node.Id,
        ParentNodeId = node.ParentNodeId,
        SortOrder = node.SortOrder,
        WbsCode = node.WbsCode,
        NodeType = string.Equals(node.NodeType, PrjVocabulary.WbsMilestone, StringComparison.Ordinal) ? WbsNodeType.Milestone : WbsNodeType.WorkPackage,
        PlannedHours = node.PlannedHours,
        ActualHours = node.ActualHours,
        PlannedCost = node.PlannedCost,
        ActualCost = node.ActualCost,
        PlannedRevenue = node.PlannedRevenue,
        PercentComplete = node.PercentComplete,
        StartDate = node.StartDate,
        EndDate = node.EndDate,
    };
}
