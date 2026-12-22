// <copyright file="GelatoHaccpReadingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// A single HACCP thermal curve reading recorded on a gelato lot.
/// </summary>
/// <param name="At">The timestamp of the reading.</param>
/// <param name="TemperatureCelsius">The measured temperature in degrees Celsius.</param>
/// <param name="Phase">The optional thermal phase ("heat", "cool", "age", "harden").</param>
public sealed record GelatoHaccpReadingDto(
    [property: JsonPropertyName("at")] DateTimeOffset At,
    [property: JsonPropertyName("temperature_celsius")] decimal TemperatureCelsius,
    [property: JsonPropertyName("phase")] string? Phase);
