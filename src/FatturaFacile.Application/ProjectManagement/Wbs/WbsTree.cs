// <copyright file="WbsTree.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>The nodes and links of the WBS of one project.</summary>
/// <param name="Project">The project.</param>
/// <param name="Nodes">The nodes.</param>
/// <param name="Links">The links.</param>
public sealed record WbsTree(PrjProject Project, IList<PrjWbsNode> Nodes, IReadOnlyList<PrjWbsDependency> Links)
{
    /// <summary>Writes the sent fields of a node; a milestone spans no time and a done node is complete.</summary>
    /// <param name="node">The node.</param>
    /// <param name="fields">The fields.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The end precedes the start.</exception>
    public static void Apply(PrjWbsNode node, WbsNodeFields fields)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(fields);
        node.Title = fields.Title.Value ?? node.Title;
        node.NodeType = fields.NodeType.Value ?? node.NodeType;
        node.Status = fields.Status.Value ?? node.Status;
        node.RequiredRole = fields.RequiredRole.Or(node.RequiredRole);
        node.PlannedHours = Amount(fields.PlannedHours.Value, node.PlannedHours);
        node.ActualHours = Amount(fields.ActualHours.Value, node.ActualHours);
        node.PlannedCost = Amount(fields.PlannedCost.Value, node.PlannedCost);
        node.ActualCost = Amount(fields.ActualCost.Value, node.ActualCost);
        node.PlannedRevenue = Amount(fields.PlannedRevenue.Value, node.PlannedRevenue);
        node.StartDate = fields.StartDate.Or(node.StartDate);
        node.EndDate = fields.EndDate.Or(node.EndDate);
        node.PercentComplete = Amount(fields.PercentComplete.Value, node.PercentComplete);
        node.AssignedUserId = fields.AssignedUserId.Or(node.AssignedUserId);
        node.CostCenterCode = fields.CostCenterCode.Or(node.CostCenterCode);
        node.DeliverableNotes = fields.DeliverableNotes.Or(node.DeliverableNotes);
        node.IsBillableMilestone = fields.IsBillableMilestone.Value ?? node.IsBillableMilestone;
        node.BillingAmount = Amount(fields.BillingAmount.Value, node.BillingAmount);
        node.BillingPercent = Amount(fields.BillingPercent.Value, node.BillingPercent);
        if (string.Equals(node.NodeType, PrjVocabulary.WbsMilestone, StringComparison.Ordinal))
        {
            node.EndDate = node.StartDate ?? node.EndDate;
        }

        if (string.Equals(fields.Status.Value, PrjVocabulary.WbsDone, StringComparison.Ordinal) && fields.PercentComplete.Value is null)
        {
            node.PercentComplete = 100m;
        }

        if (node.EndDate < node.StartDate)
        {
            throw PrjErrors.WbsEndBeforeStart();
        }
    }

    /// <summary>Gets a node and all its descendants.</summary>
    /// <param name="rootId">The node.</param>
    /// <returns>The identifiers.</returns>
    public IReadOnlySet<Guid> Subtree(Guid rootId)
    {
        var children = Nodes.Where(n => n.ParentNodeId.HasValue).ToLookup(n => n.ParentNodeId!.Value, n => n.Id);
        var found = new HashSet<Guid>();
        var pending = new Stack<Guid>([rootId]);
        while (pending.TryPop(out var id))
        {
            if (!found.Add(id))
            {
                continue;
            }

            foreach (var child in children[id])
            {
                pending.Push(child);
            }
        }

        return found;
    }

    /// <summary>Refuses a link end that is not a leaf node of the project.</summary>
    /// <param name="nodeId">The node.</param>
    /// <param name="field">The field.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The node cannot be linked.</exception>
    public void EnsureLeaf(Guid nodeId, string field)
    {
        if (!Nodes.Any(n => n.Id == nodeId) || Nodes.Any(n => n.ParentNodeId == nodeId))
        {
            throw PrjErrors.WbsDependencyNeedsLeaf(field);
        }
    }

    /// <summary>Refuses a parent that is not a node of the project, is a milestone or is a leaf with links.</summary>
    /// <param name="parentId">The parent.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The parent is foreign or a milestone.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">The parent is a leaf with links.</exception>
    public void EnsureCanHaveChildren(Guid parentId)
    {
        var parent = Nodes.FirstOrDefault(n => n.Id == parentId) ?? throw PrjErrors.WbsParentNotInProject();
        if (string.Equals(parent.NodeType, PrjVocabulary.WbsMilestone, StringComparison.Ordinal))
        {
            throw PrjErrors.WbsMilestoneParent("parent_node_id");
        }

        if (!Nodes.Any(n => n.ParentNodeId == parent.Id) && Links.Any(d => d.PredecessorNodeId == parent.Id || d.SuccessorNodeId == parent.Id))
        {
            throw PrjErrors.WbsParentHasDependencies();
        }
    }

    /// <summary>Moves a node under a parent at a position (last when none is given).</summary>
    /// <param name="node">The node.</param>
    /// <param name="parentId">The new parent, null for the top level.</param>
    /// <param name="position">The position among the siblings.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The move would not leave a tree.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">The new parent is a leaf with links.</exception>
    public void Move(PrjWbsNode node, Guid? parentId, int? position)
    {
        ArgumentNullException.ThrowIfNull(node);
        if (parentId is { } parent)
        {
            if (Subtree(node.Id).Contains(parent))
            {
                throw PrjErrors.WbsMoveBelowItself();
            }

            if (parent != node.ParentNodeId)
            {
                EnsureCanHaveChildren(parent);
            }
        }

        node.ParentNodeId = parentId;
        Place(node, position);
    }

    /// <summary>Puts a node at a position among its siblings, shifting the following ones.</summary>
    /// <param name="node">The node.</param>
    /// <param name="position">The position, null for the last one.</param>
    public void Place(PrjWbsNode node, int? position)
    {
        ArgumentNullException.ThrowIfNull(node);
        var siblings = Nodes.Where(n => n.ParentNodeId == node.ParentNodeId && n.Id != node.Id).ToList();
        var target = position ?? (siblings.Count == 0 ? 1 : siblings.Max(n => n.SortOrder) + 1);
        foreach (var sibling in siblings.Where(n => n.SortOrder >= target))
        {
            sibling.SortOrder++;
        }

        node.SortOrder = target;
    }

    private static decimal Amount(decimal? sent, decimal current) => sent is { } value ? Math.Round(value, 2, MidpointRounding.AwayFromZero) : current;
}
