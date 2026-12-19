// <copyright file="FrontierMunicipalitySummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The municipality of residence of a frontier worker.</summary>
public sealed record FrontierMunicipalitySummaryDto
{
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
}
