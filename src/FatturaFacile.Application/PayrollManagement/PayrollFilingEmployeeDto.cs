// <copyright file="PayrollFilingEmployeeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>What the closed payslips of a period add up to for an employee, in Swiss francs.</summary>
public sealed record PayrollFilingEmployeeDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string EmployeeName { get; init; } = string.Empty;

    /// <summary>Gets the Swiss social security (AHV) number.</summary>
    public string? AhvNumber { get; init; }

    /// <summary>Gets the Italian tax code.</summary>
    public string? ItalianTaxCode { get; init; }

    /// <summary>Gets the work canton.</summary>
    public string? WorkCanton { get; init; }

    /// <summary>Gets the number of payslips.</summary>
    public int Payslips { get; init; }

    /// <summary>Gets the gross salary.</summary>
    public string GrossSalary { get; init; } = "0.00";

    /// <summary>Gets the basis of the withholding tax.</summary>
    public string WithholdingTaxBasis { get; init; } = "0.00";

    /// <summary>Gets the withholding tax.</summary>
    public string WithholdingTax { get; init; } = "0.00";

    /// <summary>Gets the mandatory social contributions the employer reports.</summary>
    public string SocialContributions { get; init; } = "0.00";
}
