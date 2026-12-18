// <copyright file="TimesheetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Timesheets;

/// <summary>The hours of an employee on a day, with their labour cost.</summary>
public sealed record TimesheetDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number shown to people.</summary>
    public string TimesheetNumber { get; init; } = string.Empty;

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string? EmployeeName { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the day worked.</summary>
    public DateOnly WorkDate { get; init; }

    /// <summary>Gets the regular hours.</summary>
    public decimal RegularHours { get; init; }

    /// <summary>Gets the overtime hours.</summary>
    public decimal OvertimeHours { get; init; }

    /// <summary>Gets the regular and overtime hours together.</summary>
    public decimal TotalHours { get; init; }

    /// <summary>Gets the hours that can be billed.</summary>
    public decimal BillableHours { get; init; }

    /// <summary>Gets the hourly cost of the employee.</summary>
    public decimal HourlyCostRate { get; init; }

    /// <summary>Gets the labour cost of the hours.</summary>
    public decimal TotalLaborCost { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;
}
