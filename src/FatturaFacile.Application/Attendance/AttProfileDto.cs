// <copyright file="AttProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The labour regime of an employee.</summary>
public sealed record AttProfileDto
{
    /// <summary>Gets the labour law.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the recording mode.</summary>
    public string RecordingMode { get; init; } = string.Empty;

    /// <summary>Gets or initializes a value indicating whether the position may be read at the punch.</summary>
    public bool GeolocationEnabled { get; init; }

    /// <summary>Gets the instant the privacy notice was accepted.</summary>
    public string? GpsConsentAcceptedAt { get; init; }

    /// <summary>Gets the time zone.</summary>
    public string Timezone { get; init; } = string.Empty;

    /// <summary>Gets the id of the stored attendance rules, null for the default.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets or initializes a value indicating whether the employee has no stored profile.</summary>
    public bool IsDefault { get; init; }

    /// <summary>Gets the person.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the labour regime.</summary>
    public string CountryRegime { get; init; } = string.Empty;

    /// <summary>Gets the recording regime of a Swiss employee.</summary>
    public string? SwissSecoRegime { get; init; }

    /// <summary>Gets the recording regime that applies.</summary>
    public string? EffectiveRegime { get; init; }

    /// <summary>Gets the tracking mode.</summary>
    public string TrackingMode { get; init; } = string.Empty;

    /// <summary>Gets or initializes a value indicating whether the employee signed the waiver of the recording.</summary>
    public bool IndividualWaiverSigned { get; init; }

    /// <summary>Gets the day the agreement on the recording was signed.</summary>
    public string? WaiverSignedAt { get; init; }

    /// <summary>Gets the annual gross salary in francs.</summary>
    public double? AnnualGrossSalaryChf { get; init; }

    /// <summary>Gets the contractual week in minutes.</summary>
    public int WeeklyContractualMinutes { get; init; }

    /// <summary>Gets the contractual week in minutes.</summary>
    public int ContractualWeeklyMinutes { get; init; }

    /// <summary>Gets the contractual day in minutes.</summary>
    public int ContractualDailyMinutes { get; init; }

    /// <summary>Gets the legal weekly maximum in minutes.</summary>
    public int SwissMaxWeeklyLegalMinutes { get; init; }

    /// <summary>Gets or initializes a value indicating whether the employee is a cross-border commuter.</summary>
    public bool IsCrossBorderCommuter { get; init; }

    /// <summary>Gets the telework quota in percent.</summary>
    public double TeleworkMaxPercentage { get; init; }

    /// <summary>Gets or initializes a value indicating whether the employee earns meal vouchers.</summary>
    public bool MealVoucherEligible { get; init; }

    /// <summary>Gets the minutes a day must last to earn a meal voucher.</summary>
    public int MealVoucherMinWorkedMinutes { get; init; }

    /// <summary>Gets or initializes a value indicating whether an on-site punch must be inside a geofence.</summary>
    public bool GeofencingRequiredOnsite { get; init; }

    /// <summary>Gets or initializes a value indicating whether the employee may work remotely.</summary>
    public bool AllowRemoteSmartWorking { get; init; }

    /// <summary>Gets or initializes a value indicating whether a missing mandatory break is deducted.</summary>
    public bool AutoDeductMandatoryBreak { get; init; }

    /// <summary>Gets the badge.</summary>
    public string? BadgeIdentifier { get; init; }

    /// <summary>Gets the employee, when the response lists or shows the profile of somebody.</summary>
    public AttEmployeeDto? Employee { get; init; }
}
