// <copyright file="AttSettingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The attendance configuration of the company.</summary>
public sealed record AttSettingDto
{
    /// <summary>Gets the id, null for the default.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets or initializes a value indicating whether the configuration was never saved.</summary>
    public bool IsDefault { get; init; }

    /// <summary>Gets the default regime.</summary>
    public string DefaultCountryRegime { get; init; } = string.Empty;

    /// <summary>Gets the standard daily minutes.</summary>
    public int StandardDailyMinutes { get; init; }

    /// <summary>Gets the standard weekly minutes.</summary>
    public int StandardWeeklyMinutes { get; init; }

    /// <summary>Gets the annual overtime cap in minutes.</summary>
    public int AnnualOvertimeCapMinutes { get; init; }

    /// <summary>Gets the geofence enforcement mode.</summary>
    public string GeofenceEnforcementMode { get; init; } = string.Empty;

    /// <summary>Gets the translation key of the privacy notice.</summary>
    public string GpsPrivacyDisclosureKey { get; init; } = string.Empty;

    /// <summary>Gets the retention lock in years.</summary>
    public int RetentionLockYears { get; init; }
}
