// <copyright file="WbsNodeFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>The fields a WBS node can be created and changed with.</summary>
public abstract record WbsNodeFields
{
    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the parent node.</summary>
    public Optional<Guid?> ParentNodeId { get; init; }

    /// <summary>Gets the position among the siblings.</summary>
    public Optional<int?> SortOrder { get; init; }

    /// <summary>Gets the kind of node.</summary>
    public Optional<string?> NodeType { get; init; }

    /// <summary>Gets the status.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets the required role.</summary>
    public Optional<string?> RequiredRole { get; init; }

    /// <summary>Gets the planned hours.</summary>
    public Optional<decimal?> PlannedHours { get; init; }

    /// <summary>Gets the actual hours.</summary>
    public Optional<decimal?> ActualHours { get; init; }

    /// <summary>Gets the planned cost.</summary>
    public Optional<decimal?> PlannedCost { get; init; }

    /// <summary>Gets the actual cost.</summary>
    public Optional<decimal?> ActualCost { get; init; }

    /// <summary>Gets the planned revenue.</summary>
    public Optional<decimal?> PlannedRevenue { get; init; }

    /// <summary>Gets the start.</summary>
    public Optional<DateOnly?> StartDate { get; init; }

    /// <summary>Gets the end.</summary>
    public Optional<DateOnly?> EndDate { get; init; }

    /// <summary>Gets the percent complete.</summary>
    public Optional<decimal?> PercentComplete { get; init; }

    /// <summary>Gets the responsible person.</summary>
    public Optional<Guid?> AssignedUserId { get; init; }

    /// <summary>Gets the cost center code.</summary>
    public Optional<string?> CostCenterCode { get; init; }

    /// <summary>Gets the notes on the deliverable.</summary>
    public Optional<string?> DeliverableNotes { get; init; }

    /// <summary>Gets the billable milestone flag.</summary>
    public Optional<bool?> IsBillableMilestone { get; init; }

    /// <summary>Gets the billed amount.</summary>
    public Optional<decimal?> BillingAmount { get; init; }

    /// <summary>Gets the billed percentage.</summary>
    public Optional<decimal?> BillingPercent { get; init; }
}
