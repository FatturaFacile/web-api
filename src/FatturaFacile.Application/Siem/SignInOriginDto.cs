// <copyright file="SignInOriginDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>Where sign-ins came from.</summary>
public sealed record SignInOriginDto
{
    /// <summary>Gets the country.</summary>
    public string CountryCode { get; init; } = string.Empty;

    /// <summary>Gets the city.</summary>
    public string? City { get; init; }

    /// <summary>Gets the latitude.</summary>
    public double? Latitude { get; init; }

    /// <summary>Gets the longitude.</summary>
    public double? Longitude { get; init; }

    /// <summary>Gets the successful sign-ins.</summary>
    public int Logins { get; init; }

    /// <summary>Gets or initializes a value indicating whether an impossible travel was flagged.</summary>
    public bool Anomalous { get; init; }
}
