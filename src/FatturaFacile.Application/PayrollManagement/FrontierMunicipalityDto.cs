// <copyright file="FrontierMunicipalityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A municipality of the border zone list as returned to clients.</summary>
public sealed record FrontierMunicipalityDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the ISTAT code.</summary>
    public string IstatCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the province.</summary>
    public string? Province { get; init; }

    /// <summary>Gets the distance from the border in kilometres.</summary>
    public double? DistanceKm { get; init; }

    /// <summary>Gets a value indicating whether the municipality is in the border zone.</summary>
    public bool InBorderZone { get; init; }

    /// <summary>Gets a value indicating whether the row was compared with the official list.</summary>
    public bool Verified { get; init; }

    /// <summary>Gets a value indicating whether the row is the shared list (no company).</summary>
    public bool IsGeneric { get; init; }
}
