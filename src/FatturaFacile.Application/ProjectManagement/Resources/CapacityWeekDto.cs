// <copyright file="CapacityWeekDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Resources;

/// <summary>The planned load of a person in one week.</summary>
public sealed record CapacityWeekDto
{
    /// <summary>Gets the ISO week.</summary>
    public string Week { get; init; } = string.Empty;

    /// <summary>Gets the Monday of the week.</summary>
    public DateOnly WeekStart { get; init; }

    /// <summary>Gets the hours the person can work.</summary>
    public decimal CapacityHours { get; init; }

    /// <summary>Gets the hours planned on tasks.</summary>
    public decimal AllocatedHours { get; init; }

    /// <summary>Gets the hours left.</summary>
    public decimal AvailableHours { get; init; }

    /// <summary>Gets the load in percent of the capacity; none without capacity.</summary>
    public decimal? UtilisationPercentage { get; init; }

    /// <summary>Gets a value indicating whether the load exceeds the capacity.</summary>
    public bool IsOverAllocated { get; init; }
}
