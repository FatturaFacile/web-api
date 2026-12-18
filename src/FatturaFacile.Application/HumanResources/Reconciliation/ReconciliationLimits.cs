// <copyright file="ReconciliationLimits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.TimeReports;

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>
/// The reference values of the rules checked before a payroll month is locked. None is legal advice: collective agreements and
/// the company policy may set other limits.
/// </summary>
public static class ReconciliationLimits
{
    /// <summary>The shortest reason that overrides blocking anomalies when locking a month.</summary>
    public const int OverrideReasonMinimumLength = 10;

    /// <summary>The yearly overtime limit of Italy, in minutes (250 hours, art. 5 D.Lgs. 66/2003).</summary>
    public const int ItalianAnnualOvertimeMinutes = 15000;

    /// <summary>The surplus over the target, in minutes, that is flagged when no overtime rule exists.</summary>
    public const int WithoutRuleMinimumMinutes = 60;

    /// <summary>The daily rest below which Switzerland has a violation, in minutes (8 hours).</summary>
    public const int SwissRestViolationMinutes = 480;

    /// <summary>The daily rest below which Switzerland has a reduced rest, in minutes (11 hours).</summary>
    public const int SwissRestReducedMinutes = 660;

    /// <summary>The weekly hours of a full-time employee in Switzerland.</summary>
    public const decimal SwissFullTimeWeeklyHours = 42m;

    /// <summary>The weekly hours of a full-time employee in Italy.</summary>
    public const decimal ItalianFullTimeWeeklyHours = 40m;

    /// <summary>The weekly average limit of Italy, in minutes (48 hours).</summary>
    public const int ItalianWeeklyAverageMinutes = 2880;

    /// <summary>The daily rest minimum of Italy, in minutes (11 hours).</summary>
    public const int ItalianRestMinutes = 660;

    /// <summary>Gets the weekly hours of a full-time employee of a jurisdiction.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <returns>The hours.</returns>
    public static decimal FullTimeWeeklyHours(string jurisdiction) =>
        string.Equals(jurisdiction, TimeJurisdictions.Italy, StringComparison.Ordinal) ? ItalianFullTimeWeeklyHours : SwissFullTimeWeeklyHours;
}
