// <copyright file="AttSiteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>A geofence site.</summary>
public sealed record AttSiteDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the address.</summary>
    public string? Address { get; init; }

    /// <summary>Gets the country.</summary>
    public string CountryCode { get; init; } = string.Empty;

    /// <summary>Gets the latitude.</summary>
    public double Latitude { get; init; }

    /// <summary>Gets the longitude.</summary>
    public double Longitude { get; init; }

    /// <summary>Gets the radius in meters.</summary>
    public int RadiusMeters { get; init; }

    /// <summary>Gets the allowed Wi-Fi network names.</summary>
    public IReadOnlyList<string> AllowedWifiSsids { get; init; } = [];

    /// <summary>Gets or initializes a value indicating whether a terminal secret is active.</summary>
    public bool HasKioskToken { get; init; }

    /// <summary>Gets the instant the terminal secret was issued.</summary>
    public string? KioskTokenIssuedAt { get; init; }

    /// <summary>Gets or initializes a value indicating whether the site is used.</summary>
    public bool IsActive { get; init; }
}
