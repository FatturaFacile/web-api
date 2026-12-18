// <copyright file="GeofenceSiteFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>The fields of a geofence site.</summary>
public sealed record GeofenceSiteFields
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the address.</summary>
    public Optional<string?> Address { get; init; }

    /// <summary>Gets the country.</summary>
    public Optional<string?> CountryCode { get; init; }

    /// <summary>Gets the latitude.</summary>
    public Optional<decimal?> Latitude { get; init; }

    /// <summary>Gets the longitude.</summary>
    public Optional<decimal?> Longitude { get; init; }

    /// <summary>Gets the radius in meters.</summary>
    public Optional<int?> RadiusMeters { get; init; }

    /// <summary>Gets the allowed Wi-Fi network names.</summary>
    public Optional<IReadOnlyList<string>?> AllowedWifiSsids { get; init; }

    /// <summary>Gets a value indicating whether the site is used.</summary>
    public Optional<bool?> IsActive { get; init; }
}
