// <copyright file="PayrollCostAllocationRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The cost of a run charged to a cost center.</summary>
public sealed record PayrollCostAllocationRowDto
{
    /// <summary>Gets the cost center; empty for the employees without one.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the code of the cost center.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the name of the cost center.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the number of employees.</summary>
    public int Employees { get; init; }

    /// <summary>Gets the gross salaries.</summary>
    public string GrossSalary { get; init; } = "0.00";

    /// <summary>Gets the contributions of the employer.</summary>
    public string EmployerContributions { get; init; } = "0.00";

    /// <summary>Gets the gross salaries and the contributions of the employer.</summary>
    public string TotalCost { get; init; } = "0.00";
}
