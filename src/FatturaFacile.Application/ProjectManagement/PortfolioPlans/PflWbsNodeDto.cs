// <copyright file="PflWbsNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>A WBS node.</summary>
public sealed record PflWbsNodeDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the project id.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the parent node id.</summary>
    public Guid? ParentNodeId { get; init; }

    /// <summary>Gets the wbs code.</summary>
    public string WbsCode { get; init; } = string.Empty;

    /// <summary>Gets the sort order.</summary>
    public int SortOrder { get; init; }

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the assigned role.</summary>
    public string? AssignedRole { get; init; }

    /// <summary>Gets the assignee id.</summary>
    public Guid? AssigneeId { get; init; }

    /// <summary>Gets the node type.</summary>
    public string NodeType { get; init; } = string.Empty;

    /// <summary>Gets the duration days.</summary>
    public int DurationDays { get; init; }

    /// <summary>Gets the planned hours.</summary>
    public decimal PlannedHours { get; init; }

    /// <summary>Gets the actual hours.</summary>
    public decimal ActualHours { get; init; }

    /// <summary>Gets the planned cost.</summary>
    public decimal PlannedCost { get; init; }

    /// <summary>Gets the actual cost.</summary>
    public decimal ActualCost { get; init; }

    /// <summary>Gets the planned revenue.</summary>
    public decimal PlannedRevenue { get; init; }

    /// <summary>Gets the start date.</summary>
    public DateOnly? StartDate { get; init; }

    /// <summary>Gets the end date.</summary>
    public DateOnly? EndDate { get; init; }

    /// <summary>Gets the percent complete.</summary>
    public decimal PercentComplete { get; init; }

    /// <summary>Gets the kanban status.</summary>
    public string KanbanStatus { get; init; } = string.Empty;

    /// <summary>Gets the early start.</summary>
    public int EarlyStart { get; init; }

    /// <summary>Gets the early finish.</summary>
    public int EarlyFinish { get; init; }

    /// <summary>Gets the late start.</summary>
    public int LateStart { get; init; }

    /// <summary>Gets the late finish.</summary>
    public int LateFinish { get; init; }

    /// <summary>Gets the total float days.</summary>
    public int TotalFloatDays { get; init; }

    /// <summary>Gets the free float days.</summary>
    public int FreeFloatDays { get; init; }

    /// <summary>Gets or initializes a value indicating whether the node is critical.</summary>
    public bool IsCritical { get; init; }
}
