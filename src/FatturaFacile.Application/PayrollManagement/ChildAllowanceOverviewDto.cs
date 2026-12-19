// <copyright file="ChildAllowanceOverviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The child allowances of the employees for a month.</summary>
public sealed record ChildAllowanceOverviewDto
{
    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the month.</summary>
    public int Month { get; init; }

    /// <summary>Gets the total number of children that give right to the child allowance.</summary>
    public int ChildCount { get; init; }

    /// <summary>Gets the total number of children that give right to the education allowance.</summary>
    public int EducationCount { get; init; }

    /// <summary>Gets the monthly total with two decimals.</summary>
    public string MonthlyTotal { get; init; } = "0.00";

    /// <summary>Gets the employees with children, by name.</summary>
    public IReadOnlyList<ChildAllowanceEmployeeDto> Employees { get; init; } = [];
}
