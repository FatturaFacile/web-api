// <copyright file="SaveTimeProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.TimeProfiles;

/// <summary>
/// Saves the time profile of a user. The recording is detailed unless an agreement is on file (art. 73a and 73b OLL 1), so
/// the fields of the agreement are required as soon as the recording is not the detailed one. A field that is not sent
/// keeps its value.
/// </summary>
public sealed record SaveTimeProfileCommand : ICommand<TimeProfileDto>, ITransactionalRequest
{
    /// <summary>Gets the user.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the recording mode.</summary>
    public Optional<string?> Mode { get; init; }

    /// <summary>Gets the jurisdiction (IT or CH).</summary>
    public Optional<string?> Jurisdiction { get; init; }

    /// <summary>Gets the date the agreement was signed.</summary>
    public Optional<DateOnly?> AgreementDate { get; init; }

    /// <summary>Gets the first day the agreement is in force.</summary>
    public Optional<DateOnly?> AgreementValidFrom { get; init; }

    /// <summary>Gets the last day the agreement is in force.</summary>
    public Optional<DateOnly?> AgreementValidTo { get; init; }

    /// <summary>Gets who agreed: "collective" or "individual".</summary>
    public Optional<string?> AgreementBasis { get; init; }

    /// <summary>Gets the share of the working time the employee organizes freely, in percent.</summary>
    public Optional<int?> AutonomyPercent { get; init; }

    /// <summary>Gets the reference of the collective agreement.</summary>
    public Optional<string?> CollectiveAgreementReference { get; init; }

    /// <summary>Gets the annual gross salary of the waiver.</summary>
    public Optional<decimal?> AnnualGrossSalary { get; init; }

    /// <summary>Gets the legal weekly maximum, in hours (45 or 50).</summary>
    public Optional<int?> LegalMaxWeeklyHours { get; init; }

    /// <summary>Gets the contractual weekly hours.</summary>
    public Optional<decimal?> WeeklyHours { get; init; }

    /// <summary>Gets the working days a week.</summary>
    public Optional<int?> WorkDaysPerWeek { get; init; }

    /// <summary>Gets the hire date.</summary>
    public Optional<DateOnly?> HireDate { get; init; }

    /// <summary>Gets the termination date.</summary>
    public Optional<DateOnly?> TerminationDate { get; init; }

    /// <summary>Gets the canton.</summary>
    public Optional<string?> Canton { get; init; }

    /// <summary>Gets the reason of the change, written to the history.</summary>
    public Optional<string?> Reason { get; init; }
}
