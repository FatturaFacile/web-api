// <copyright file="SizeLookupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Lookups;

/// <summary>
/// A harness size with the measures it fits.
/// </summary>
/// <param name="Value">The size.</param>
/// <param name="MinHeightCm">The smallest height.</param>
/// <param name="MaxHeightCm">The largest height.</param>
/// <param name="MinWeightKg">The smallest weight.</param>
/// <param name="MaxWeightKg">The largest weight.</param>
public sealed record SizeLookupDto(string Value, int MinHeightCm, int MaxHeightCm, int MinWeightKg, int MaxWeightKg);
