// <copyright file="EmployerCostInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.EmployerCost;

/// <summary>
/// The content of an employer cost calculation. The insurer and fund rates depend on the contracts of the company, so there is no
/// preset: an omitted one counts as zero.
/// </summary>
public sealed class EmployerCostInput
{
    /// <summary>Gets the calendar year of the rates.</summary>
    public int? Year { get; init; }

    /// <summary>Gets the gross salary in CHF.</summary>
    public decimal? Amount { get; init; }

    /// <summary>Gets what the amount stands for, "month" or "year".</summary>
    public string? Period { get; init; }

    /// <summary>Gets the number of salaries in the year, 12 or 13.</summary>
    public int? SalariesPerYear { get; init; }

    /// <summary>Gets the year of birth, for the pension age credit.</summary>
    public int? BirthYear { get; init; }

    /// <summary>Gets the canton of work.</summary>
    public string? Canton { get; init; }

    /// <summary>Gets the monthly pension contribution of the employer; the statutory minimum when omitted.</summary>
    public decimal? BvgMonthly { get; init; }

    /// <summary>Gets the occupational accident rate, in percent.</summary>
    public decimal? BuRatePercent { get; init; }

    /// <summary>Gets the share of the daily sickness premium the employer pays, in percent.</summary>
    public decimal? KtgRatePercent { get; init; }

    /// <summary>Gets the family allowance fund rate, in percent.</summary>
    public decimal? FakRatePercent { get; init; }

    /// <summary>Gets the rate of other cantonal funds, in percent.</summary>
    public decimal? OtherFundsRatePercent { get; init; }

    /// <summary>Gets the administration fee of the compensation office, in percent of the AHV contributions of both parties.</summary>
    public decimal? AdministrationRatePercent { get; init; }

    /// <summary>Gets the non-occupational accident rate of the employee, only used for the employee net.</summary>
    public decimal? NbuRatePercent { get; init; }
}
