// <copyright file="AbsenteeismDepartmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>The absenteeism of a department.</summary>
public sealed record AbsenteeismDepartmentDto
{
    /// <summary>Gets the department; null for people without one.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the name of the department.</summary>
    public string? DepartmentName { get; init; }

    /// <summary>Gets the days of unplanned leave.</summary>
    public decimal AbsenceDays { get; init; }

    /// <summary>Gets the working days the people were scheduled.</summary>
    public int ScheduledDays { get; init; }

    /// <summary>Gets the absence days as a percentage of the scheduled days.</summary>
    public decimal? AbsenteeismRate { get; init; }
}
