// <copyright file="KanbanItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>A leaf work item on the Kanban board.</summary>
public sealed record KanbanItemDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the WBS code.</summary>
    public string WbsCode { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the kind.</summary>
    public string NodeType { get; init; } = string.Empty;

    /// <summary>Gets the required role.</summary>
    public string? RequiredRole { get; init; }

    /// <summary>Gets the progress.</summary>
    public decimal PercentComplete { get; init; }

    /// <summary>Gets the planned hours.</summary>
    public decimal PlannedHours { get; init; }

    /// <summary>Gets the actual hours.</summary>
    public decimal ActualHours { get; init; }

    /// <summary>Gets the end.</summary>
    public DateOnly? EndDate { get; init; }

    /// <summary>Gets the total float.</summary>
    public int? TotalFloatDays { get; init; }

    /// <summary>Gets a value indicating whether the item is critical.</summary>
    public bool IsCritical { get; init; }
}
