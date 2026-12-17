// <copyright file="WbsNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>A node of the multilevel WBS with its computed schedule.</summary>
public sealed record WbsNodeDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the parent node.</summary>
    public Guid? ParentNodeId { get; init; }

    /// <summary>Gets the WBS code.</summary>
    public string WbsCode { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the kind of node.</summary>
    public string NodeType { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the required role.</summary>
    public string? RequiredRole { get; init; }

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

    /// <summary>Gets the start.</summary>
    public DateOnly? StartDate { get; init; }

    /// <summary>Gets the end.</summary>
    public DateOnly? EndDate { get; init; }

    /// <summary>Gets the percent complete.</summary>
    public decimal PercentComplete { get; init; }

    /// <summary>Gets the position among the siblings.</summary>
    public int SortOrder { get; init; }

    /// <summary>Gets the earliest start.</summary>
    public DateOnly? EarlyStart { get; init; }

    /// <summary>Gets the earliest finish.</summary>
    public DateOnly? EarlyFinish { get; init; }

    /// <summary>Gets the latest start.</summary>
    public DateOnly? LateStart { get; init; }

    /// <summary>Gets the latest finish.</summary>
    public DateOnly? LateFinish { get; init; }

    /// <summary>Gets the total float in working days.</summary>
    public int? TotalFloatDays { get; init; }

    /// <summary>Gets the free float in working days.</summary>
    public int? FreeFloatDays { get; init; }

    /// <summary>Gets a value indicating whether the node is on the critical path.</summary>
    public bool IsCritical { get; init; }

    /// <summary>Gets the responsible person.</summary>
    public Guid? AssignedUserId { get; init; }

    /// <summary>Gets the cost center code.</summary>
    public string? CostCenterCode { get; init; }

    /// <summary>Gets the notes on the deliverable.</summary>
    public string? DeliverableNotes { get; init; }

    /// <summary>Gets a value indicating whether the node is a billable milestone.</summary>
    public bool IsBillableMilestone { get; init; }

    /// <summary>Gets the billed amount.</summary>
    public decimal BillingAmount { get; init; }

    /// <summary>Gets the billed percentage.</summary>
    public decimal BillingPercent { get; init; }
}
