// <copyright file="GeoLocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>Where an address is.</summary>
public sealed record GeoLocation
{
    /// <summary>Gets the unknown location.</summary>
    public static GeoLocation Unknown { get; } = new();

    /// <summary>Gets or sets the ISO country.</summary>
    public string? Country { get; set; }

    /// <summary>Gets or sets the city.</summary>
    public string? City { get; set; }

    /// <summary>Gets or sets the latitude.</summary>
    public double? Latitude { get; set; }

    /// <summary>Gets or sets the longitude.</summary>
    public double? Longitude { get; set; }
}
