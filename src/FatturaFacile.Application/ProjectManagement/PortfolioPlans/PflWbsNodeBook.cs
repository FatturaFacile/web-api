// <copyright file="PflWbsNodeBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Writes the sent values of a WBS node onto it.</summary>
public static class PflWbsNodeBook
{
    /// <summary>Applies the sent fields.</summary>
    /// <param name="node">The node.</param>
    /// <param name="fields">The sent values.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The end date is before the start date.</exception>
    public static void Apply(Domain.ProjectManagement.PflWbsNode node, PflWbsNodeFields fields)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(fields);
        node.ParentNodeId = fields.ParentNodeId.Or(node.ParentNodeId);
        node.SortOrder = fields.SortOrder.Value ?? node.SortOrder;
        node.Title = fields.Title.Value ?? node.Title;
        node.Description = fields.Description.Or(node.Description);
        node.AssignedRole = fields.AssignedRole.Or(node.AssignedRole);
        node.AssigneeId = fields.AssigneeId.Or(node.AssigneeId);
        node.NodeType = fields.NodeType.Value ?? node.NodeType;
        node.DurationDays = fields.DurationDays.Value ?? node.DurationDays;
        node.PlannedHours = Amount(fields.PlannedHours.Value, node.PlannedHours);
        node.ActualHours = Amount(fields.ActualHours.Value, node.ActualHours);
        node.PlannedCost = Amount(fields.PlannedCost.Value, node.PlannedCost);
        node.ActualCost = Amount(fields.ActualCost.Value, node.ActualCost);
        node.PlannedRevenue = Amount(fields.PlannedRevenue.Value, node.PlannedRevenue);
        node.StartDate = fields.StartDate.Or(node.StartDate);
        node.EndDate = fields.EndDate.Or(node.EndDate);
        node.PercentComplete = Amount(fields.PercentComplete.Value, node.PercentComplete);
        node.KanbanStatus = fields.KanbanStatus.Value ?? node.KanbanStatus;
        if (node.EndDate < node.StartDate)
        {
            throw PflErrors.NodeEndBeforeStart();
        }
    }

    private static decimal Amount(decimal? sent, decimal current) =>
        sent is { } value ? Math.Round(value, 2, MidpointRounding.AwayFromZero) : current;
}
