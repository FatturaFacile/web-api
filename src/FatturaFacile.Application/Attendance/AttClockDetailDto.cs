// <copyright file="AttClockDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>What a punch adds to its clock event.</summary>
public sealed record AttClockDetailDto
{
    /// <summary>Gets the local day.</summary>
    public string WorkDate { get; init; } = string.Empty;

    /// <summary>Gets the work mode.</summary>
    public string WorkMode { get; init; } = string.Empty;

    /// <summary>Gets the channel.</summary>
    public string Channel { get; init; } = string.Empty;

    /// <summary>Gets the matched site.</summary>
    public Guid? SiteId { get; init; }

    /// <summary>Gets or initializes a value indicating whether the position was inside the geofence.</summary>
    public bool? IsWithinGeofence { get; init; }

    /// <summary>Gets or initializes a value indicating whether the Wi-Fi network matched.</summary>
    public bool WifiSsidMatched { get; init; }

    /// <summary>Gets the distance from the site.</summary>
    public int? DistanceMeters { get; init; }

    /// <summary>Gets the accuracy of the position.</summary>
    public int? AccuracyMeters { get; init; }

    /// <summary>Gets the badge or device payload.</summary>
    public string? BadgeOrDeviceIdentifier { get; init; }
}
