// <copyright file="PayrollErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The business errors of the payroll module.</summary>
public static class PayrollErrors
{
    /// <summary>The employee does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException EmployeeNotFound() => new("payroll_employee_not_found", "Employee not found.", parameters: null);

    /// <summary>The payslip does not exist for the employee.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException PayslipNotFound() => new("payroll_payslip_not_found", "Payslip not found.", parameters: null);

    /// <summary>The statement needs an exchange rate and neither the request nor the parameters of the year give one.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ExchangeRateMissing() => new(
        "payroll_frontier_exchange_rate_missing",
        "exchange_rate",
        "The exchange rate is missing: send it with the request or set the average rate of the year in the legal parameters.");
}
