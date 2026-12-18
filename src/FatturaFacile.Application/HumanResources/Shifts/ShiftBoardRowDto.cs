// <copyright file="ShiftBoardRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>An employee of the board with the shifts of the period.</summary>
public sealed record ShiftBoardRowDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string EmployeeName { get; init; } = string.Empty;

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the shifts of the period.</summary>
    public IReadOnlyList<ShiftCellDto> Shifts { get; init; } = [];
}
