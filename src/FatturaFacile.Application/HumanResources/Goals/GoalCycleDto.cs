// <copyright file="GoalCycleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>A goal cycle.</summary>
public sealed record GoalCycleDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the first day.</summary>
    public DateOnly StartsOn { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly EndsOn { get; init; }

    /// <summary>Gets the status (draft, active or closed).</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the instant the cycle was closed.</summary>
    public DateTime? ClosedAt { get; init; }
}
