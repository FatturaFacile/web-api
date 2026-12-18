// <copyright file="PflWbsNodeFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>The values a WBS node can be given; a field that was not sent keeps its value.</summary>
public abstract record PflWbsNodeFields
{
    /// <summary>Gets the project of the node.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the parent node; null puts the node at the top level.</summary>
    public Optional<Guid?> ParentNodeId { get; init; }

    /// <summary>Gets the position among the siblings.</summary>
    public Optional<int?> SortOrder { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the role the node is assigned to.</summary>
    public Optional<string?> AssignedRole { get; init; }

    /// <summary>Gets the assigned user.</summary>
    public Optional<Guid?> AssigneeId { get; init; }

    /// <summary>Gets the node type.</summary>
    public Optional<string?> NodeType { get; init; }

    /// <summary>Gets the duration in days.</summary>
    public Optional<int?> DurationDays { get; init; }

    /// <summary>Gets the planned hours.</summary>
    public Optional<decimal?> PlannedHours { get; init; }

    /// <summary>Gets the worked hours.</summary>
    public Optional<decimal?> ActualHours { get; init; }

    /// <summary>Gets the planned cost.</summary>
    public Optional<decimal?> PlannedCost { get; init; }

    /// <summary>Gets the incurred cost.</summary>
    public Optional<decimal?> ActualCost { get; init; }

    /// <summary>Gets the planned revenue.</summary>
    public Optional<decimal?> PlannedRevenue { get; init; }

    /// <summary>Gets the start date.</summary>
    public Optional<DateOnly?> StartDate { get; init; }

    /// <summary>Gets the end date.</summary>
    public Optional<DateOnly?> EndDate { get; init; }

    /// <summary>Gets the progress percentage.</summary>
    public Optional<decimal?> PercentComplete { get; init; }

    /// <summary>Gets the Kanban column.</summary>
    public Optional<string?> KanbanStatus { get; init; }
}
