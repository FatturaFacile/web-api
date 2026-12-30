// <copyright file="ApiaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// An apiary.
/// </summary>
public sealed record ApiaryDto
{
    /// <summary>Gets or initializes the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets or initializes the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets or initializes the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets or initializes the country.</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets or initializes the municipality.</summary>
    public string? Municipality { get; init; }

    /// <summary>Gets or initializes the province or canton.</summary>
    public string? ProvinceCanton { get; init; }

    /// <summary>Gets or initializes the registry code.</summary>
    public string? RegistryCode { get; init; }

    /// <summary>Gets or initializes the apiary type.</summary>
    public string ApiaryType { get; init; } = string.Empty;

    /// <summary>Gets or initializes the latitude.</summary>
    public decimal? Latitude { get; init; }

    /// <summary>Gets or initializes the longitude.</summary>
    public decimal? Longitude { get; init; }

    /// <summary>Gets or initializes the altitude in metres.</summary>
    public int? AltitudeM { get; init; }

    /// <summary>Gets or initializes the foraging radius in metres.</summary>
    public int ForagingRadiusM { get; init; }

    /// <summary>Gets or initializes the flora notes.</summary>
    public string? FloraNotes { get; init; }

    /// <summary>Gets or initializes the blooming calendar.</summary>
    public string? BloomingCalendar { get; init; }

    /// <summary>Gets or initializes the weather notes.</summary>
    public string? WeatherNotes { get; init; }

    /// <summary>Gets or initializes a value indicating whether the apiary is in use.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets or initializes the number of hives; absent after a create or an update.</summary>
    public int? HivesCount { get; init; }
}
