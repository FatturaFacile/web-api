// <copyright file="PpeSizeRange.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// The measures a harness size fits.
/// </summary>
/// <param name="Size">One of <see cref="PpeSizes"/>.</param>
/// <param name="MinHeightCm">The smallest height.</param>
/// <param name="MaxHeightCm">The largest height.</param>
/// <param name="MinWeightKg">The smallest weight.</param>
/// <param name="MaxWeightKg">The largest weight.</param>
public sealed record PpeSizeRange(string Size, int MinHeightCm, int MaxHeightCm, int MinWeightKg, int MaxWeightKg);
