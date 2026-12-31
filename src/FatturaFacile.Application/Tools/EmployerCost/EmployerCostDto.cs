// <copyright file="EmployerCostDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Tools.Payroll;

namespace FatturaFacile.Application.Tools.EmployerCost;

/// <summary>The estimate of what an employee costs.</summary>
/// <param name="Year">The calendar year.</param>
/// <param name="SalariesPerYear">The number of salaries.</param>
/// <param name="Gross">The gross salary.</param>
/// <param name="Lines">The contributions of the employer.</param>
/// <param name="Contributions">Their sum.</param>
/// <param name="Total">Gross and contributions.</param>
/// <param name="AverageMonth">The total of the year spread over twelve months.</param>
/// <param name="SurchargePercent">The contributions as a share of the gross.</param>
/// <param name="BvgCoordinatedSalary">The statutory insured salary of the pension fund.</param>
/// <param name="BvgLegalMonthly">The statutory monthly pension contribution of the employer.</param>
/// <param name="EmployeeNet">The net of the employee before tax, with the statutory pension deduction.</param>
/// <param name="Warnings">The codes of <see cref="ToolPayrollWarnings"/>.</param>
public sealed record EmployerCostDto(
    int Year,
    int SalariesPerYear,
    ToolPayrollAmountDto Gross,
    IReadOnlyList<ToolPayrollLineDto> Lines,
    ToolPayrollAmountDto Contributions,
    ToolPayrollAmountDto Total,
    decimal AverageMonth,
    decimal SurchargePercent,
    decimal BvgCoordinatedSalary,
    decimal BvgLegalMonthly,
    ToolPayrollAmountDto EmployeeNet,
    IReadOnlyList<string> Warnings);
