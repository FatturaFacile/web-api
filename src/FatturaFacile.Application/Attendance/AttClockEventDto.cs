// <copyright file="AttClockEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>A punch with its attendance detail.</summary>
public sealed record AttClockEventDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the person.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the local day.</summary>
    public string WorkDate { get; init; } = string.Empty;

    /// <summary>Gets the instant in UTC.</summary>
    public string OccurredAt { get; init; } = string.Empty;

    /// <summary>Gets the local instant.</summary>
    public string OccurredAtLocal { get; init; } = string.Empty;

    /// <summary>Gets the time zone.</summary>
    public string Timezone { get; init; } = string.Empty;

    /// <summary>Gets the punch kind.</summary>
    public string EventType { get; init; } = string.Empty;

    /// <summary>Gets the work mode.</summary>
    public string WorkMode { get; init; } = string.Empty;

    /// <summary>Gets the channel.</summary>
    public string Channel { get; init; } = string.Empty;

    /// <summary>Gets the duration of a daily entry.</summary>
    public int? DurationMinutes { get; init; }

    /// <summary>Gets the latitude.</summary>
    public double? GeoLatitude { get; init; }

    /// <summary>Gets the longitude.</summary>
    public double? GeoLongitude { get; init; }

    /// <summary>Gets the accuracy of the position.</summary>
    public int? GeoAccuracyMeters { get; init; }

    /// <summary>Gets the matched site.</summary>
    public Guid? VirtualGeofenceSiteId { get; init; }

    /// <summary>Gets the position was inside the geofence, null without a check.</summary>
    public bool? IsWithinGeofence { get; init; }

    /// <summary>Gets or initializes a value indicating whether the Wi-Fi network matched.</summary>
    public bool WifiSsidMatched { get; init; }

    /// <summary>Gets the badge or device.</summary>
    public string? BadgeOrDeviceIdentifier { get; init; }

    /// <summary>Gets or initializes a value indicating whether the punch was entered by hand.</summary>
    public bool IsManualCorrection { get; init; }

    /// <summary>Gets the correction request.</summary>
    public Guid? CorrectionRequestId { get; init; }

    /// <summary>Gets why the punch was entered by hand.</summary>
    public string? AnomalyReason { get; init; }

    /// <summary>Gets who recorded the punch.</summary>
    public Guid? RecordedByUserId { get; init; }

    /// <summary>Gets the address of the caller.</summary>
    public string? IpAddress { get; init; }

    /// <summary>Gets the device.</summary>
    public string? DeviceInfo { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the status, recorded or rectified.</summary>
    public string Status { get; init; } = string.Empty;
}
