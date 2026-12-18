// <copyright file="SaveAttendanceSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Changes the attendance configuration of the company: only the fields that are sent change.</summary>
public sealed record SaveAttendanceSettingsCommand : ICommand<AttSettingDto>, ITransactionalRequest
{
    /// <summary>Gets the default regime.</summary>
    public Optional<string?> DefaultCountryRegime { get; init; }

    /// <summary>Gets the standard daily minutes.</summary>
    public Optional<int?> StandardDailyMinutes { get; init; }

    /// <summary>Gets the standard weekly minutes.</summary>
    public Optional<int?> StandardWeeklyMinutes { get; init; }

    /// <summary>Gets the annual overtime cap in minutes.</summary>
    public Optional<int?> AnnualOvertimeCapMinutes { get; init; }

    /// <summary>Gets the geofence enforcement mode.</summary>
    public Optional<string?> GeofenceEnforcementMode { get; init; }

    /// <summary>Gets the translation key of the privacy notice.</summary>
    public Optional<string?> GpsPrivacyDisclosureKey { get; init; }

    /// <summary>Gets the retention lock in years.</summary>
    public Optional<int?> RetentionLockYears { get; init; }
}
