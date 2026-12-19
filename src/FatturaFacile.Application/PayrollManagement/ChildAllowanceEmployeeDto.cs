// <copyright file="ChildAllowanceEmployeeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The child allowances of an employee for a month.</summary>
public sealed record ChildAllowanceEmployeeDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string EmployeeName { get; init; } = string.Empty;

    /// <summary>Gets the canton of work.</summary>
    public string? WorkCanton { get; init; }

    /// <summary>Gets a value indicating whether the canton has a family allowance rate valid in the month.</summary>
    public bool RateFound { get; init; }

    /// <summary>Gets the number of children that give right to the child allowance.</summary>
    public int ChildCount { get; init; }

    /// <summary>Gets the number of children that give right to the education allowance.</summary>
    public int EducationCount { get; init; }

    /// <summary>Gets the monthly total with two decimals.</summary>
    public string MonthlyTotal { get; init; } = "0.00";

    /// <summary>Gets the children.</summary>
    public IReadOnlyList<ChildAllowanceChildDto> Children { get; init; } = [];
}
