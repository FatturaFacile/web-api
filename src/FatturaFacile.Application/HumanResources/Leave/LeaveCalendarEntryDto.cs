// <copyright file="LeaveCalendarEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>One absence of the calendar, without reason or certificate.</summary>
public sealed record LeaveCalendarEntryDto
{
    /// <summary>Gets the request.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string? EmployeeName { get; init; }

    /// <summary>Gets the department of the employee.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the code of the leave type.</summary>
    public string? LeaveTypeCode { get; init; }

    /// <summary>Gets the name of the leave type.</summary>
    public string? LeaveTypeName { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly StartDate { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly EndDate { get; init; }

    /// <summary>Gets the hours.</summary>
    public decimal TotalHours { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;
}
