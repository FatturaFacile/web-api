// <copyright file="BvgThresholds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payroll.Swiss;

/// <summary>
/// The BVG/LPP limit amounts in force from 1 January of a year. They are chosen by the year of the payroll period, never by
/// the date of the calculation, so a payslip of a past year keeps the figures of that year.
/// Source of the 2027 amounts: BSV, "Beträge gültig ab dem 1. Januar 2027" (Federal Council decision of 2 October 2026).
/// </summary>
/// <param name="ValidFromYear">The first year the amounts apply to.</param>
/// <param name="EntryThreshold">The minimum annual salary that is insured.</param>
/// <param name="CoordinationDeduction">The coordination deduction.</param>
/// <param name="MaximumSalary">The upper limit of the annual salary.</param>
/// <param name="MinimumCoordinatedSalary">The minimum coordinated salary.</param>
public sealed record BvgThresholds(
    int ValidFromYear,
    decimal EntryThreshold,
    decimal CoordinationDeduction,
    decimal MaximumSalary,
    decimal MinimumCoordinatedSalary)
{
    private static readonly BvgThresholds[] History =
    [
        new(2025, 22_680m, 26_460m, 90_720m, 3_780m),
        new(2027, 23_040m, 26_880m, 92_160m, 3_840m),
    ];

    /// <summary>Gets the amounts of a payroll year; years before the first known set use that set.</summary>
    /// <param name="year">The year of the payroll period.</param>
    /// <returns>The amounts in force.</returns>
    public static BvgThresholds ForYear(int year) => Array.FindLast(History, t => t.ValidFromYear <= year) ?? History[0];

    /// <summary>Returns the annual coordinated (insured) salary for an annual salary.</summary>
    /// <param name="annualSalary">The annual salary.</param>
    /// <returns>The coordinated salary (0 below the entry threshold).</returns>
    public decimal CoordinatedSalary(decimal annualSalary) =>
        annualSalary < EntryThreshold
            ? 0m
            : Math.Max(Math.Min(annualSalary, MaximumSalary) - CoordinationDeduction, MinimumCoordinatedSalary);
}
