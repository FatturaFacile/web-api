// <copyright file="PayrollLabourCostRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The labour cost of a department or a site.</summary>
public sealed record PayrollLabourCostRowDto
{
    /// <summary>Gets the key of the group: the department or the work canton; empty for the employees without one.</summary>
    public string? Key { get; init; }

    /// <summary>Gets the name of the group.</summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>Gets the number of employees.</summary>
    public int Employees { get; init; }

    /// <summary>Gets the number of payslips.</summary>
    public int Payslips { get; init; }

    /// <summary>Gets the gross salaries.</summary>
    public string GrossSalary { get; init; } = "0.00";

    /// <summary>Gets the contributions of the employer.</summary>
    public string EmployerContributions { get; init; } = "0.00";

    /// <summary>Gets the gross salaries and the contributions of the employer.</summary>
    public string TotalCost { get; init; } = "0.00";
}
