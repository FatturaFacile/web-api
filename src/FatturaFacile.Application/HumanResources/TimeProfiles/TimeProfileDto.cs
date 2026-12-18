// <copyright file="TimeProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeProfiles;

/// <summary>How the working time of a user is recorded and what the law allows.</summary>
public sealed record TimeProfileDto
{
    /// <summary>Gets the user.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets a value indicating whether a profile was saved: without one the defaults are shown.</summary>
    public bool IsConfigured { get; init; }

    /// <summary>Gets the recording mode: Detailed, Simplified or Waived.</summary>
    public string Mode { get; init; } = string.Empty;

    /// <summary>Gets the jurisdiction (IT or CH).</summary>
    public string? Jurisdiction { get; init; }

    /// <summary>Gets the date the agreement on the recording was signed.</summary>
    public DateOnly? AgreementDate { get; init; }

    /// <summary>Gets the first day the agreement is in force.</summary>
    public DateOnly? AgreementValidFrom { get; init; }

    /// <summary>Gets the last day the agreement is in force.</summary>
    public DateOnly? AgreementValidTo { get; init; }

    /// <summary>Gets who agreed to the simplified recording.</summary>
    public string? AgreementBasis { get; init; }

    /// <summary>Gets the share of the working time the employee organizes freely, in percent.</summary>
    public int? AutonomyPercent { get; init; }

    /// <summary>Gets the reference of the collective agreement that allows the waiver.</summary>
    public string? CollectiveAgreementReference { get; init; }

    /// <summary>Gets a value indicating whether the annual gross salary of the waiver is on file: the salary is never returned.</summary>
    public bool SalaryThresholdMet { get; init; }

    /// <summary>Gets the legal weekly maximum, in hours.</summary>
    public int LegalMaxWeeklyHours { get; init; }

    /// <summary>Gets the contractual weekly hours.</summary>
    public decimal WeeklyHours { get; init; }

    /// <summary>Gets the working days a week.</summary>
    public int WorkDaysPerWeek { get; init; }

    /// <summary>Gets the hire date, when it differs from the employee record.</summary>
    public DateOnly? HireDate { get; init; }

    /// <summary>Gets the termination date, when it differs from the employee record.</summary>
    public DateOnly? TerminationDate { get; init; }

    /// <summary>Gets the canton that decides the public holidays.</summary>
    public string? Canton { get; init; }

    /// <summary>Gets a value indicating whether the user regularly works at night.</summary>
    public bool IsRegularNightWorker { get; init; }
}
