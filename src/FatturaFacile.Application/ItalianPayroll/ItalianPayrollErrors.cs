// <copyright file="ItalianPayrollErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>The business errors of the Italian payroll module.</summary>
public static class ItalianPayrollErrors
{
    /// <summary>The period does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException PeriodNotFound() =>
        new("italian_payroll_period_not_found", "Payroll period not found.", parameters: null);

    /// <summary>The payslip distribution does not exist for the employee.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException DistributionNotFound() =>
        new("italian_payroll_distribution_not_found", "Payslip not found.", parameters: null);

    /// <summary>The distribution has no document of the requested kind, or its file is gone.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException DocumentNotFound() =>
        new("italian_payroll_document_not_found", "The document is not available.", parameters: null);

    /// <summary>The accounting figures of the period were already imported.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException AccountingAlreadyImported() =>
        new("italian_payroll_accounting_already_imported", "The accounting figures of the period were already imported.");

    /// <summary>A ledger account of a role is not configured.</summary>
    /// <param name="role">The role.</param>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException AccountNotConfigured(string role) =>
        RequestValidationException.ForField("gl_accounts", $"Configure the {role} ledger account before importing the accounting figures.");

    /// <summary>The figures of the consultant do not balance.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException Unbalanced() =>
        RequestValidationException.ForField("net_payable", "The net payable must equal the gross wages minus the employee INPS withholding, the IRPEF and the surtaxes.");
}
