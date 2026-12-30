// <copyright file="ToolPayrollRates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.Application.Tools.Payroll;

/// <summary>
/// The statutory rates the payroll tools apply to a calendar year. The federal figures are the ones of the payroll module
/// (<see cref="PayrollSwissSettings"/>); the BVG amounts and age credits stay in the Swiss payroll rules.
/// </summary>
/// <param name="Year">The calendar year.</param>
/// <param name="AhvRatePercent">The AHV/IV/EO rate of each party.</param>
/// <param name="AlvRatePercent">The ALV rate of each party.</param>
/// <param name="AlvCeiling">The annual ALV ceiling.</param>
/// <param name="UvgCeiling">The annual UVG ceiling.</param>
/// <param name="BvgEmployerSharePercent">The share of the BVG age credit the employer pays.</param>
/// <param name="ValaisEmployeeFamilyFundPercent">
/// The family allowance contribution of the employees in canton Valais (decisions of the Valais State Council of 16 October 2025
/// for 2026 and of 15 October 2026 for 2027, as published by the Federal Compensation Office).
/// </param>
/// <param name="FederalRatesConfirmed">
/// Whether an official publication for the year confirms the AHV, ALV and ceiling figures; when not, they are the ones in force
/// the year before.
/// </param>
public sealed record ToolPayrollRates(
    int Year,
    decimal AhvRatePercent,
    decimal AlvRatePercent,
    decimal AlvCeiling,
    decimal UvgCeiling,
    decimal BvgEmployerSharePercent,
    decimal ValaisEmployeeFamilyFundPercent,
    bool FederalRatesConfirmed)
{
    private static readonly ToolPayrollRates[] Known =
    [
        Federal(2026, valaisEmployeeFamilyFundPercent: 0.13m, confirmed: true),
        Federal(2027, valaisEmployeeFamilyFundPercent: 0.10m, confirmed: false),
    ];

    /// <summary>Gets the calendar years the tools can calculate.</summary>
    public static IReadOnlyList<int> Years { get; } = [.. Known.Select(rates => rates.Year)];

    /// <summary>Gets the rates of a year.</summary>
    /// <param name="year">One of <see cref="Years"/>.</param>
    /// <returns>The rates.</returns>
    /// <exception cref="ArgumentOutOfRangeException">When there are no rates for the year.</exception>
    public static ToolPayrollRates ForYear(int year) => Array.Find(Known, rates => rates.Year == year)
        ?? throw new ArgumentOutOfRangeException(nameof(year), year, "No payroll rates for this year.");

    private static ToolPayrollRates Federal(int year, decimal valaisEmployeeFamilyFundPercent, bool confirmed) => new(
        year,
        PayrollSwissSettings.DefaultAhvRatePercent,
        PayrollSwissSettings.DefaultAlvRatePercent,
        PayrollSwissSettings.DefaultAnnualCeiling,
        PayrollSwissSettings.DefaultAnnualCeiling,
        PayrollSwissSettings.DefaultBvgEmployerSharePercent,
        valaisEmployeeFamilyFundPercent,
        confirmed);
}
