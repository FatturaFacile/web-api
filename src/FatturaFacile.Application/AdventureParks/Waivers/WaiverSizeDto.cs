// <copyright file="WaiverSizeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Waivers;

/// <summary>
/// The measures a harness size fits.
/// </summary>
/// <param name="Size">The size.</param>
/// <param name="MinHeightCm">The smallest height.</param>
/// <param name="MaxHeightCm">The largest height.</param>
/// <param name="MinWeightKg">The smallest weight.</param>
/// <param name="MaxWeightKg">The largest weight.</param>
public sealed record WaiverSizeDto(string Size, int MinHeightCm, int MaxHeightCm, int MinWeightKg, int MaxWeightKg);
