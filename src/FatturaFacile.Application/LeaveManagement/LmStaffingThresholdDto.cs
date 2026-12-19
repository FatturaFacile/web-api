// <copyright file="LmStaffingThresholdDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>The minimum staffing of a department.</summary>
public sealed record LmStaffingThresholdDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the department.</summary>
    public Guid DepartmentId { get; init; }

    /// <summary>Gets the name of the department.</summary>
    public string? DepartmentName { get; init; }

    /// <summary>Gets the fewest people who must be present.</summary>
    public int MinPresentCount { get; init; }

    /// <summary>Gets the smallest share of the department who must be present, in percent.</summary>
    public decimal MinPresentPercent { get; init; }

    /// <summary>Gets a value indicating whether a request that breaks the minimum is refused.</summary>
    public bool EnforceHardBlock { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public string? EffectiveFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public string? EffectiveTo { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets a value indicating whether the threshold is used.</summary>
    public bool IsActive { get; init; }
}
