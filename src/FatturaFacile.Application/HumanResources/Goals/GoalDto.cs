// <copyright file="GoalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>A goal with its key results.</summary>
public record GoalDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the cycle.</summary>
    public Guid GoalCycleId { get; init; }

    /// <summary>Gets the goal this one cascades from.</summary>
    public Guid? ParentGoalId { get; init; }

    /// <summary>Gets the level (company, team or employee).</summary>
    public string Level { get; init; } = string.Empty;

    /// <summary>Gets the employee of an employee goal.</summary>
    public Guid? EmployeeId { get; init; }

    /// <summary>Gets the team of a team goal.</summary>
    public Guid? TeamId { get; init; }

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the weight among the sibling goals.</summary>
    public decimal Weight { get; init; }

    /// <summary>Gets the due day.</summary>
    public DateOnly? DueOn { get; init; }

    /// <summary>Gets the status (draft, active, completed or cancelled).</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the progress, from 0 to 100.</summary>
    public decimal Progress { get; init; }

    /// <summary>Gets the key results.</summary>
    public IReadOnlyList<GoalKeyResultDto> KeyResults { get; init; } = [];
}
