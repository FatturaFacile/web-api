// <copyright file="TaskFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>The fields a task can be created and changed with.</summary>
public abstract record TaskFields
{
    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the WBS code.</summary>
    public Optional<string?> WbsCode { get; init; }

    /// <summary>Gets the position.</summary>
    public Optional<int?> SortOrder { get; init; }

    /// <summary>Gets the phase.</summary>
    public Optional<Guid?> PhaseId { get; init; }

    /// <summary>Gets the milestone.</summary>
    public Optional<Guid?> MilestoneId { get; init; }

    /// <summary>Gets the parent task.</summary>
    public Optional<Guid?> ParentTaskId { get; init; }

    /// <summary>Gets the status.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets the priority.</summary>
    public Optional<string?> Priority { get; init; }

    /// <summary>Gets the planned start.</summary>
    public Optional<DateOnly?> PlannedStartDate { get; init; }

    /// <summary>Gets the planned end.</summary>
    public Optional<DateOnly?> PlannedEndDate { get; init; }

    /// <summary>Gets the estimated hours.</summary>
    public Optional<decimal?> EstimatedHours { get; init; }
}
