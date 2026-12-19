// <copyright file="LmStaffingCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>The outcome of checking the minimum staffing of a department over the days of a request.</summary>
public sealed record LmStaffingCheckDto
{
    /// <summary>Gets a value indicating whether the minimum is broken on some day.</summary>
    public bool Breached { get; init; }

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the name of the department.</summary>
    public string? DepartmentName { get; init; }

    /// <summary>Gets the people of the department still employed.</summary>
    public int TotalActiveEmployees { get; init; }

    /// <summary>Gets the fewest people who must be present.</summary>
    public int MinPresentCount { get; init; }

    /// <summary>Gets the smallest share of the department who must be present.</summary>
    public decimal MinPresentPercent { get; init; }

    /// <summary>Gets the people who must be present: the greater of the count and the share.</summary>
    public int EffectiveMinRequired { get; init; }

    /// <summary>Gets a value indicating whether a request that breaks the minimum is refused.</summary>
    public bool EnforceHardBlock { get; init; }

    /// <summary>Gets the days below the minimum.</summary>
    public IReadOnlyList<LmCriticalDayDto> CriticalDays { get; init; } = [];
}
