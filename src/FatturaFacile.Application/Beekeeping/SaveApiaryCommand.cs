// <copyright file="SaveApiaryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Creates or partially updates an apiary.
/// </summary>
public sealed record SaveApiaryCommand : ICommand<ApiaryDto>
{
    /// <summary>Gets or initializes the apiary when updating; <see langword="null"/> when creating.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets or initializes the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets or initializes the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets or initializes the country.</summary>
    public Optional<string?> Country { get; init; }

    /// <summary>Gets or initializes the municipality.</summary>
    public Optional<string?> Municipality { get; init; }

    /// <summary>Gets or initializes the province or canton.</summary>
    public Optional<string?> ProvinceCanton { get; init; }

    /// <summary>Gets or initializes the registry code.</summary>
    public Optional<string?> RegistryCode { get; init; }

    /// <summary>Gets or initializes the apiary type.</summary>
    public Optional<string?> ApiaryType { get; init; }

    /// <summary>Gets or initializes the latitude.</summary>
    public Optional<decimal?> Latitude { get; init; }

    /// <summary>Gets or initializes the longitude.</summary>
    public Optional<decimal?> Longitude { get; init; }

    /// <summary>Gets or initializes the altitude.</summary>
    public Optional<int?> AltitudeM { get; init; }

    /// <summary>Gets or initializes the foraging radius.</summary>
    public Optional<int?> ForagingRadiusM { get; init; }

    /// <summary>Gets or initializes the flora notes.</summary>
    public Optional<string?> FloraNotes { get; init; }

    /// <summary>Gets or initializes the blooming calendar.</summary>
    public Optional<string?> BloomingCalendar { get; init; }

    /// <summary>Gets or initializes the weather notes.</summary>
    public Optional<string?> WeatherNotes { get; init; }

    /// <summary>Gets or initializes whether the apiary is in use.</summary>
    public Optional<bool?> IsActive { get; init; }
}
