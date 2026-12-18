// <copyright file="SaveAttendanceSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Attendance;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="SaveAttendanceSettingsCommand"/>.</summary>
public sealed class SaveAttendanceSettingsCommandValidator : AbstractValidator<SaveAttendanceSettingsCommand>
{
    private const int MaximumRetentionYears = 50;

    /// <summary>Initializes a new instance of the <see cref="SaveAttendanceSettingsCommandValidator"/> class.</summary>
    public SaveAttendanceSettingsCommandValidator()
    {
        this.Check<SaveAttendanceSettingsCommand>((command, failures) =>
        {
            ContractRules.OneOf(failures, "default_country_regime", command.DefaultCountryRegime, Presence.RequiredWhenSent, AttJurisdictions.All);
            AttRules.Range(failures, "standard_daily_minutes", command.StandardDailyMinutes, 60, 1440);
            AttRules.Range(failures, "standard_weekly_minutes", command.StandardWeeklyMinutes, 60, 3600);
            AttRules.Range(failures, "annual_overtime_cap_minutes", command.AnnualOvertimeCapMinutes, 0, 60000);
            ContractRules.OneOf(failures, "geofence_enforcement_mode", command.GeofenceEnforcementMode, Presence.RequiredWhenSent, AttEnforcementModes.All);
            ContractRules.Text(failures, "gps_privacy_disclosure_key", command.GpsPrivacyDisclosureKey, Presence.RequiredWhenSent, 120);
            AttRules.Range(failures, "retention_lock_years", command.RetentionLockYears, AttSetting.MinimumRetentionYears, MaximumRetentionYears);
        });
    }
}
