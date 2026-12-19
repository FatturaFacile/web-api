// <copyright file="PayrollYearEndDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The summary of a year of payroll: what every employee earned and paid in the closed runs.</summary>
public sealed record PayrollYearEndDto
{
    /// <summary>Gets the calendar year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the employees with their totals, by name.</summary>
    public IReadOnlyList<PayrollFilingEmployeeDto> Employees { get; init; } = [];
}
