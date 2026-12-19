// <copyright file="GoalDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>A goal with its key results, check-ins, parent and child goals.</summary>
public sealed record GoalDetailDto : GoalDto
{
    /// <summary>Gets the check-ins, newest first.</summary>
    public IReadOnlyList<GoalCheckInDto> CheckIns { get; init; } = [];

    /// <summary>Gets the goal this one cascades from.</summary>
    public GoalDto? Parent { get; init; }

    /// <summary>Gets the goals that cascade from this one.</summary>
    public IReadOnlyList<GoalDto> Children { get; init; } = [];
}
