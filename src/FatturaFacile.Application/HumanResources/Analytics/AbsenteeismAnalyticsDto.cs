// <copyright file="AbsenteeismAnalyticsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>The absenteeism of a range, from the approved leave requests.</summary>
public sealed record AbsenteeismAnalyticsDto
{
    /// <summary>Gets the first day.</summary>
    public DateOnly From { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly To { get; init; }

    /// <summary>Gets the weekdays the people were employed.</summary>
    public int ScheduledDays { get; init; }

    /// <summary>Gets the days of unplanned leave.</summary>
    public decimal AbsenceDays { get; init; }

    /// <summary>Gets the days of planned leave.</summary>
    public decimal PlannedLeaveDays { get; init; }

    /// <summary>Gets the absence days as a percentage of the scheduled days.</summary>
    public decimal? AbsenteeismRate { get; init; }

    /// <summary>Gets all the leave days as a percentage of the scheduled days.</summary>
    public decimal? TotalLeaveRate { get; init; }

    /// <summary>Gets the leave by category, the longest first.</summary>
    public IReadOnlyList<AbsenteeismCategoryDto> ByCategory { get; init; } = [];

    /// <summary>Gets the absenteeism by department.</summary>
    public IReadOnlyList<AbsenteeismDepartmentDto> ByDepartment { get; init; } = [];
}
