// <copyright file="ShiftViolationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>A finding of the working time rules on a planned day.</summary>
public sealed record ShiftViolationDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string EmployeeName { get; init; } = string.Empty;

    /// <summary>Gets the day (the Monday for a week finding).</summary>
    public DateOnly Date { get; init; }

    /// <summary>Gets the finding.</summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the finding stops the publication unless it is acknowledged.</summary>
    public bool IsBlocking { get; init; }
}
