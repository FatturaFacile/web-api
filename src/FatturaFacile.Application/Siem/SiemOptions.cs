// <copyright file="SiemOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>SIEM settings (section "Siem").</summary>
public sealed class SiemOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "Siem";

    /// <summary>Gets or sets a value indicating whether events, journal entries and errors are recorded.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Gets or sets the window of the brute force detection, in minutes.</summary>
    public int BruteForceWindowMinutes { get; set; } = 15;

    /// <summary>Gets or sets the failures from one address that make a burst.</summary>
    public int BruteForceAddressThreshold { get; set; } = 10;

    /// <summary>Gets or sets the failures against one account that make a burst.</summary>
    public int BruteForceAccountThreshold { get; set; } = 5;

    /// <summary>Gets or sets a value indicating whether impossible travel is detected.</summary>
    public bool ImpossibleTravelEnabled { get; set; } = true;

    /// <summary>Gets or sets the fastest plausible speed in km/h.</summary>
    public double MaxSpeedKmh { get; set; } = 900;

    /// <summary>Gets or sets the distance below which nothing is flagged.</summary>
    public double MinDistanceKm { get; set; } = 50;

    /// <summary>Gets or sets how long an address stays blocked for a user after an impossible travel.</summary>
    public int BlockMinutes { get; set; } = 60;

    /// <summary>Gets or sets a value indicating whether the geolocation headers of a trusted edge are read.</summary>
    public bool TrustGeoHeaders { get; set; }

    /// <summary>Gets the static geolocations by exact address or CIDR network.</summary>
    public IDictionary<string, GeoLocation> GeoOverrides { get; } = new Dictionary<string, GeoLocation>(StringComparer.Ordinal);

    /// <summary>Gets or sets the HMAC key of the inspection packages; without it a key of the process is used.</summary>
    public string? SigningKey { get; set; }

    /// <summary>Gets or sets the most records of an inspection package.</summary>
    public int ExportMaxRows { get; set; } = 50_000;
}
