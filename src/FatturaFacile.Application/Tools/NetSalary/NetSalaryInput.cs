// <copyright file="NetSalaryInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.NetSalary;

/// <summary>The content of a net salary calculation.</summary>
public sealed class NetSalaryInput
{
    /// <summary>Gets the calendar year of the rates and tariffs.</summary>
    public int? Year { get; init; }

    /// <summary>Gets the gross salary in CHF.</summary>
    public decimal? Amount { get; init; }

    /// <summary>Gets what the amount stands for, "month" or "year".</summary>
    public string? Period { get; init; }

    /// <summary>Gets the number of salaries in the year, 12 or 13.</summary>
    public int? SalariesPerYear { get; init; }

    /// <summary>Gets the year of birth, for the pension age credit.</summary>
    public int? BirthYear { get; init; }

    /// <summary>Gets the tax situation, one of <see cref="NetSalarySituations"/>.</summary>
    public string? Situation { get; init; }

    /// <summary>Gets the canton of work, which also selects the withholding tax tariff.</summary>
    public string? Canton { get; init; }

    /// <summary>Gets the non-occupational accident rate of the employee, in percent.</summary>
    public decimal? NbuRatePercent { get; init; }

    /// <summary>Gets the monthly pension deduction of the payslip; the statutory minimum when omitted.</summary>
    public decimal? BvgMonthly { get; init; }

    /// <summary>Gets a withholding tax rate that replaces the tariff, in percent.</summary>
    public decimal? ManualSourceRatePercent { get; init; }

    /// <summary>Gets a value indicating whether the person is married.</summary>
    public bool Married { get; init; }

    /// <summary>Gets a value indicating whether the spouse has an income too.</summary>
    public bool SpouseWorks { get; init; }

    /// <summary>Gets the number of children, 0 to 9.</summary>
    public int? Children { get; init; }

    /// <summary>Gets a value indicating whether church tax applies.</summary>
    public bool Church { get; init; }

    /// <summary>Gets the workload of this employment when there are others, in percent.</summary>
    public decimal? WorkloadHerePercent { get; init; }

    /// <summary>Gets the total workload of all employments, in percent.</summary>
    public decimal? WorkloadTotalPercent { get; init; }

    /// <summary>Gets the euro one franc buys, for cross-border workers.</summary>
    public decimal? EurPerChf { get; init; }

    /// <summary>Gets the Italian regional and municipal surcharge, in percent of the taxable income.</summary>
    public decimal? ItalianSurchargePercent { get; init; }
}
