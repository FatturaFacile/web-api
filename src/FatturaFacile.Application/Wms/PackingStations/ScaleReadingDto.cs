// <copyright file="ScaleReadingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// The reading of the scale of a packing station.
/// </summary>
/// <param name="Mode">The scale mode of the station.</param>
/// <param name="Available">Whether a current weight is available.</param>
/// <param name="WeightKg">The weight in kilograms, null when not available.</param>
/// <param name="ReadAt">When the weight was read, null when never.</param>
public sealed record ScaleReadingDto(string Mode, bool Available, decimal? WeightKg, DateTime? ReadAt);
