// <copyright file="AttClockDetail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Attendance;

/// <summary>What a punch of the time clock adds to the clock event of the working time: channel, work mode, geofence check and device.</summary>
public sealed class AttClockDetail : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the clock event of the human resources working time.</summary>
    public Guid ClockEventId { get; set; }

    /// <summary>Gets or sets the person.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the local day that owns the punch.</summary>
    public DateOnly WorkDate { get; set; }

    /// <summary>Gets or sets the work mode, one of <see cref="AttWorkModes"/>.</summary>
    public string WorkMode { get; set; } = AttWorkModes.OnSiteOffice;

    /// <summary>Gets or sets the channel, one of <see cref="AttChannels"/>.</summary>
    public string Channel { get; set; } = AttChannels.Web;

    /// <summary>Gets or sets the matched geofence site.</summary>
    public Guid? SiteId { get; set; }

    /// <summary>Gets or sets a value indicating whether the position was inside the geofence, null without a check.</summary>
    public bool? IsWithinGeofence { get; set; }

    /// <summary>Gets or sets a value indicating whether the Wi-Fi network matched.</summary>
    public bool WifiSsidMatched { get; set; }

    /// <summary>Gets or sets the distance from the site in meters.</summary>
    public int? DistanceMeters { get; set; }

    /// <summary>Gets or sets the accuracy of the position in meters.</summary>
    public int? AccuracyMeters { get; set; }

    /// <summary>Gets or sets the badge, QR or NFC payload of the device.</summary>
    public string? BadgeOrDeviceIdentifier { get; set; }

    /// <summary>Gets or sets the digest that makes a repeated punch recognizable.</summary>
    public string PayloadHash { get; set; } = string.Empty;

    /// <summary>Gets or sets the address of the caller.</summary>
    public string? IpAddress { get; set; }

    /// <summary>Gets or sets the description of the device.</summary>
    public string? DeviceInfo { get; set; }

    /// <summary>Gets or sets a value indicating whether the punch was entered or approved by the personnel office.</summary>
    public bool IsManualCorrection { get; set; }

    /// <summary>Gets or sets the correction request that produced the punch.</summary>
    public Guid? CorrectionRequestId { get; set; }

    /// <summary>Gets or sets why the punch was entered by hand.</summary>
    public string? AnomalyReason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
