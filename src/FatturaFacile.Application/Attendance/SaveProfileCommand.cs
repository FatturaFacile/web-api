// <copyright file="SaveProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// Saves the labour regime profile of an employee: the working time profile of human resources (labour law, recording mode, contract hours,
/// position consent) and the attendance rules. A field that is not sent keeps its value.
/// </summary>
public sealed record SaveProfileCommand : ICommand<AttProfileDto>, ITransactionalRequest
{
    /// <summary>Gets the person, the user of the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the labour law, CH or IT (the alias country_regime is read into it).</summary>
    public Optional<string?> Jurisdiction { get; init; }

    /// <summary>Gets the recording regime of a Swiss employee; null is the full recording.</summary>
    public Optional<string?> SwissSecoRegime { get; init; }

    /// <summary>Gets the tracking mode, used when the regime is not sent.</summary>
    public Optional<string?> TrackingMode { get; init; }

    /// <summary>Gets a value indicating whether the employee signed the waiver of the recording.</summary>
    public Optional<bool?> IndividualWaiverSigned { get; init; }

    /// <summary>Gets the day the waiver was signed.</summary>
    public Optional<string?> WaiverSignedAt { get; init; }

    /// <summary>Gets the annual gross salary in francs.</summary>
    public Optional<decimal?> AnnualGrossSalaryChf { get; init; }

    /// <summary>Gets the contractual week in minutes (the alias contractual_weekly_minutes is read into it).</summary>
    public Optional<int?> WeeklyContractualMinutes { get; init; }

    /// <summary>Gets the contractual day in minutes.</summary>
    public Optional<int?> ContractualDailyMinutes { get; init; }

    /// <summary>Gets the legal weekly maximum in minutes (2700 or 3000).</summary>
    public Optional<int?> SwissMaxWeeklyLegalMinutes { get; init; }

    /// <summary>Gets a value indicating whether the employee is a cross-border commuter.</summary>
    public Optional<bool?> IsCrossBorderCommuter { get; init; }

    /// <summary>Gets the telework quota in percent.</summary>
    public Optional<decimal?> TeleworkMaxPercentage { get; init; }

    /// <summary>Gets a value indicating whether the employee earns meal vouchers.</summary>
    public Optional<bool?> MealVoucherEligible { get; init; }

    /// <summary>Gets the minutes a day must last to earn a meal voucher.</summary>
    public Optional<int?> MealVoucherMinWorkedMinutes { get; init; }

    /// <summary>Gets a value indicating whether an on-site punch must be inside a geofence.</summary>
    public Optional<bool?> GeofencingRequiredOnsite { get; init; }

    /// <summary>Gets a value indicating whether the employee may work remotely.</summary>
    public Optional<bool?> AllowRemoteSmartWorking { get; init; }

    /// <summary>Gets a value indicating whether a missing mandatory break is deducted.</summary>
    public Optional<bool?> AutoDeductMandatoryBreak { get; init; }

    /// <summary>Gets the instant the employee accepted the position check; null withdraws the consent.</summary>
    public Optional<string?> GpsConsentAcceptedAt { get; init; }

    /// <summary>Gets the badge.</summary>
    public Optional<string?> BadgeIdentifier { get; init; }
}
