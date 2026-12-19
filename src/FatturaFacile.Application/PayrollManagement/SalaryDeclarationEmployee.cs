// <copyright file="SalaryDeclarationEmployee.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>An employee in the yearly salary declaration.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="Name">The name.</param>
/// <param name="AhvNumber">The Swiss social security number.</param>
/// <param name="MonthsPaid">The number of months with a payslip.</param>
/// <param name="GrossSalary">The gross salary of the year.</param>
/// <param name="WithholdingTaxBasis">The basis of the withholding tax of the year.</param>
public sealed record SalaryDeclarationEmployee(Guid EmployeeId, string Name, string? AhvNumber, int MonthsPaid, decimal GrossSalary, decimal WithholdingTaxBasis);
