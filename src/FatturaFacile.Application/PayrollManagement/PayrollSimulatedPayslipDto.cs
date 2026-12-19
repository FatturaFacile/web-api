// <copyright file="PayrollSimulatedPayslipDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A payslip calculated for a month without being stored.</summary>
public sealed record PayrollSimulatedPayslipDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string EmployeeName { get; init; } = string.Empty;

    /// <summary>Gets the calendar year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the month (1-12).</summary>
    public int Month { get; init; }

    /// <summary>Gets the paid days of the month.</summary>
    public string PaidDays { get; init; } = "0.00";

    /// <summary>Gets the gross salary.</summary>
    public string GrossSalary { get; init; } = "0.00";

    /// <summary>Gets the basis of the old age and survivors insurance.</summary>
    public string AhvBasis { get; init; } = "0.00";

    /// <summary>Gets the basis of the unemployment insurance.</summary>
    public string AlvBasis { get; init; } = "0.00";

    /// <summary>Gets the basis of the accident insurance.</summary>
    public string UvgBasis { get; init; } = "0.00";

    /// <summary>Gets the basis of the daily sickness allowance insurance.</summary>
    public string KtgBasis { get; init; } = "0.00";

    /// <summary>Gets the insured salary of the occupational pension.</summary>
    public string BvgInsuredSalary { get; init; } = "0.00";

    /// <summary>Gets the basis of the withholding tax.</summary>
    public string WithholdingTaxBasis { get; init; } = "0.00";

    /// <summary>Gets the rate of the withholding tax in percent.</summary>
    public string WithholdingTaxRatePercent { get; init; } = "0.0000";

    /// <summary>Gets the tariff code of the withholding tax.</summary>
    public string? WithholdingTaxCode { get; init; }

    /// <summary>Gets the canton of the withholding tax.</summary>
    public string? WithholdingTaxCanton { get; init; }

    /// <summary>Gets the total of the deductions of the employee.</summary>
    public string EmployeeDeductions { get; init; } = "0.00";

    /// <summary>Gets the net salary.</summary>
    public string NetSalary { get; init; } = "0.00";

    /// <summary>Gets the amount paid out.</summary>
    public string PayoutAmount { get; init; } = "0.00";

    /// <summary>Gets the contributions of the employer.</summary>
    public string EmployerContributions { get; init; } = "0.00";

    /// <summary>Gets the warnings of the calculation.</summary>
    public IReadOnlyList<string> Warnings { get; init; } = [];

    /// <summary>Gets the lines of the payslip.</summary>
    public IReadOnlyList<PayrollSimulatedLineDto> Lines { get; init; } = [];
}
