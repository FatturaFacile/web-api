// <copyright file="AttSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Attendance;

/// <summary>The attendance configuration of a company.</summary>
public sealed class AttSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the minimum retention in years (art. 46 LL, art. 73 OLL 1).</summary>
    public static int MinimumRetentionYears => 5;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the default labour regime, CH or IT.</summary>
    public string DefaultCountryRegime { get; set; } = AttJurisdictions.Switzerland;

    /// <summary>Gets or sets the standard daily minutes.</summary>
    public int StandardDailyMinutes { get; set; } = 504;

    /// <summary>Gets or sets the standard weekly minutes.</summary>
    public int StandardWeeklyMinutes { get; set; } = 2520;

    /// <summary>Gets or sets the annual overtime cap in minutes.</summary>
    public int AnnualOvertimeCapMinutes { get; set; } = 15000;

    /// <summary>Gets or sets how a punch outside the geofence is handled, one of <see cref="AttEnforcementModes"/>.</summary>
    public string GeofenceEnforcementMode { get; set; } = AttEnforcementModes.WarnOnly;

    /// <summary>Gets or sets the translation key of the GPS privacy notice.</summary>
    public string GpsPrivacyDisclosureKey { get; set; } = "TIMBRATURE.PRIVACY.GPS_DISCLOSURE";

    /// <summary>Gets or sets the retention lock of the time records in years.</summary>
    public int RetentionLockYears { get; set; } = AttSetting.MinimumRetentionYears;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
