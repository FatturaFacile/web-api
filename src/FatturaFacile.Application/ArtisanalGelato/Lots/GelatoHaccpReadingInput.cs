// <copyright file="GelatoHaccpReadingInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// An incoming HACCP reading in <see cref="RecordGelatoHaccpReadingsCommand"/>.
/// </summary>
/// <param name="At">The timestamp of the reading.</param>
/// <param name="TemperatureCelsius">The temperature in degrees Celsius.</param>
/// <param name="Phase">The optional thermal phase.</param>
public sealed record GelatoHaccpReadingInput(
    DateTimeOffset? At,
    decimal? TemperatureCelsius,
    string? Phase);
