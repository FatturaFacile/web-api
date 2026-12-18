// <copyright file="LmGanttDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>The absence calendar of a department.</summary>
public sealed record LmGanttDto
{
    /// <summary>Gets the first day.</summary>
    public string From { get; init; } = string.Empty;

    /// <summary>Gets the last day.</summary>
    public string To { get; init; } = string.Empty;

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the country of the holidays.</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets the canton or province of the holidays.</summary>
    public string? CantonOrProvinceCode { get; init; }

    /// <summary>Gets the headcount.</summary>
    public int TotalEmployees { get; init; }

    /// <summary>Gets the minimum staffing.</summary>
    public LmGanttThresholdDto? Threshold { get; init; }

    /// <summary>Gets the days.</summary>
    public IReadOnlyList<LmGanttDayDto> Days { get; init; } = [];

    /// <summary>Gets the employee rows.</summary>
    public IReadOnlyList<LmGanttEmployeeDto> Employees { get; init; } = [];
}
