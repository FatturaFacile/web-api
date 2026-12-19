// <copyright file="ExpenseViolationRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>An expense line with policy violations.</summary>
/// <param name="LineId">The line.</param>
/// <param name="ReportId">The report.</param>
/// <param name="ReportNumber">The number of the report.</param>
/// <param name="Employee">The employee who claims the report.</param>
/// <param name="ExpenseDate">The day of the expense.</param>
/// <param name="MerchantName">The merchant.</param>
/// <param name="Amount">The amount in the currency of the report.</param>
/// <param name="Violations">The violations.</param>
public sealed record ExpenseViolationRowDto(
    Guid LineId,
    Guid ReportId,
    string ReportNumber,
    ExpenseEmployeeDto? Employee,
    DateOnly ExpenseDate,
    string MerchantName,
    decimal Amount,
    IReadOnlyList<ExpenseViolation> Violations);
