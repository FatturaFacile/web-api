// <copyright file="NetSalaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Tools.Payroll;

namespace FatturaFacile.Application.Tools.NetSalary;

/// <summary>The estimate of a net salary.</summary>
/// <param name="Year">The calendar year.</param>
/// <param name="SalariesPerYear">The number of salaries.</param>
/// <param name="Gross">The gross salary.</param>
/// <param name="Lines">The deductions.</param>
/// <param name="Deductions">Their sum.</param>
/// <param name="Net">What is left.</param>
/// <param name="BvgCoordinatedSalary">The statutory insured salary of the pension fund.</param>
/// <param name="BvgLegalMonthly">The statutory monthly pension deduction.</param>
/// <param name="Source">The withholding tax, for situations taxed at source.</param>
/// <param name="NetEur">The net in euro, for cross-border workers with an exchange rate.</param>
/// <param name="Italy">The estimate of the Italian tax, for the new cross-border regime.</param>
/// <param name="Warnings">The codes of <see cref="ToolPayrollWarnings"/>.</param>
public sealed record NetSalaryDto(
    int Year,
    int SalariesPerYear,
    ToolPayrollAmountDto Gross,
    IReadOnlyList<ToolPayrollLineDto> Lines,
    ToolPayrollAmountDto Deductions,
    ToolPayrollAmountDto Net,
    decimal BvgCoordinatedSalary,
    decimal BvgLegalMonthly,
    NetSalarySourceDto? Source,
    ToolPayrollAmountDto? NetEur,
    NetSalaryItalyDto? Italy,
    IReadOnlyList<string> Warnings);
