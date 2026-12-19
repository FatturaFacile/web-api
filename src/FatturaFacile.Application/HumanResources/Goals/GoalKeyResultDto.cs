// <copyright file="GoalKeyResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>A key result of a goal.</summary>
public sealed record GoalKeyResultDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the goal.</summary>
    public Guid GoalId { get; init; }

    /// <summary>Gets the metric.</summary>
    public string Metric { get; init; } = string.Empty;

    /// <summary>Gets the unit of the metric.</summary>
    public string? Unit { get; init; }

    /// <summary>Gets the value the metric starts from.</summary>
    public decimal StartValue { get; init; }

    /// <summary>Gets the value to reach.</summary>
    public decimal TargetValue { get; init; }

    /// <summary>Gets the value now.</summary>
    public decimal CurrentValue { get; init; }

    /// <summary>Gets the progress towards the target, from 0 to 100.</summary>
    public decimal Progress { get; init; }

    /// <summary>Gets the position among the key results of the goal.</summary>
    public int SortOrder { get; init; }
}
