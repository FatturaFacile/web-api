// <copyright file="ToolPayrollPension.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Payroll;

/// <summary>The statutory minimum pension contributions of a year, split between the two parties.</summary>
/// <param name="CoordinatedSalary">The insured salary of the year.</param>
/// <param name="CreditPercent">The age credit, employee and employer together.</param>
/// <param name="EmployeeYear">The share of the employee.</param>
/// <param name="EmployerYear">The share of the employer.</param>
public sealed record ToolPayrollPension(decimal CoordinatedSalary, decimal CreditPercent, decimal EmployeeYear, decimal EmployerYear);
