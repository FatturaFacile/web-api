// <copyright file="HiringSimulationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The result of a hiring simulation: the pay of an employee and the cost of the employer over a year.</summary>
public sealed record HiringSimulationDto
{
    /// <summary>Gets the calendar year of the rates.</summary>
    public int Year { get; init; }

    /// <summary>Gets the annual gross salary, with two decimals.</summary>
    public string AnnualGross { get; init; } = "0.00";

    /// <summary>Gets the gross salary of an installment, with two decimals.</summary>
    public string InstallmentGross { get; init; } = "0.00";

    /// <summary>Gets the number of installments of the year.</summary>
    public int SalaryInstallmentsPerYear { get; init; }

    /// <summary>Gets the share of a full time job.</summary>
    public string FteRatio { get; init; } = "1.00";

    /// <summary>Gets the insured salary of the occupational pension, with two decimals.</summary>
    public string BvgInsuredSalary { get; init; } = "0.00";

    /// <summary>Gets the contribution to the old age and survivors insurance, with two decimals.</summary>
    public string AhvEmployee { get; init; } = "0.00";

    /// <summary>Gets the contribution to the unemployment insurance, with two decimals.</summary>
    public string AlvEmployee { get; init; } = "0.00";

    /// <summary>Gets the contribution to the occupational pension, with two decimals.</summary>
    public string BvgEmployee { get; init; } = "0.00";

    /// <summary>Gets the withholding tax, with two decimals.</summary>
    public string WithholdingTax { get; init; } = "0.00";

    /// <summary>Gets the total of the deductions, with two decimals.</summary>
    public string TotalDeductions { get; init; } = "0.00";

    /// <summary>Gets the net salary of the year, with two decimals.</summary>
    public string NetAnnual { get; init; } = "0.00";

    /// <summary>Gets the net salary of an installment, with two decimals.</summary>
    public string NetMonthly { get; init; } = "0.00";

    /// <summary>Gets the contribution of the employer to the old age and survivors insurance, with two decimals.</summary>
    public string AhvEmployer { get; init; } = "0.00";

    /// <summary>Gets the contribution of the employer to the unemployment insurance, with two decimals.</summary>
    public string AlvEmployer { get; init; } = "0.00";

    /// <summary>Gets the contribution of the employer to the occupational pension, with two decimals.</summary>
    public string BvgEmployer { get; init; } = "0.00";

    /// <summary>Gets the total of the contributions of the employer, with two decimals.</summary>
    public string TotalEmployerContributions { get; init; } = "0.00";

    /// <summary>Gets the cost of the employer for the year, with two decimals.</summary>
    public string TotalCost { get; init; } = "0.00";

    /// <summary>Gets the codes of the assumptions the figures rest on.</summary>
    public IReadOnlyList<string> Assumptions { get; init; } = [];
}
