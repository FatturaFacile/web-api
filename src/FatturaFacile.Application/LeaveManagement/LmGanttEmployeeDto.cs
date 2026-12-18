// <copyright file="LmGanttEmployeeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>One employee row of a department calendar.</summary>
public sealed record LmGanttEmployeeDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the employee number.</summary>
    public string EmployeeNumber { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string EmployeeName { get; init; } = string.Empty;

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the department name.</summary>
    public string? DepartmentName { get; init; }

    /// <summary>Gets the full-time equivalent ratio.</summary>
    public decimal FteRatio { get; init; }

    /// <summary>Gets the absences.</summary>
    public IReadOnlyList<LmGanttAbsenceDto> Absences { get; init; } = [];
}
