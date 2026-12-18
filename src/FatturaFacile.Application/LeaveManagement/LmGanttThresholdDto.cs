// <copyright file="LmGanttThresholdDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>The minimum staffing applied to a department calendar.</summary>
public sealed record LmGanttThresholdDto
{
    /// <summary>Gets the fewest people present.</summary>
    public int MinPresentCount { get; init; }

    /// <summary>Gets the smallest share present, in percent.</summary>
    public decimal MinPresentPercent { get; init; }

    /// <summary>Gets the minimum that applies to the headcount.</summary>
    public int EffectiveMinRequired { get; init; }

    /// <summary>Gets a value indicating whether a breach blocks a request.</summary>
    public bool EnforceHardBlock { get; init; }
}
