// <copyright file="GoalProgressDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>The weighted progress of the goals of an employee.</summary>
public sealed record GoalProgressDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the cycle the figure is limited to, when one was asked for.</summary>
    public Guid? GoalCycleId { get; init; }

    /// <summary>Gets the weighted average progress (0-100), or null when the employee has no goal.</summary>
    public decimal? Progress { get; init; }
}
