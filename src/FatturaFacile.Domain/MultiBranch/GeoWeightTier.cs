// <copyright file="GeoWeightTier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.MultiBranch;

/// <summary>The surcharge of a line up to a weight; a tier without limit covers the heavier lines.</summary>
/// <param name="UpToKg">The largest weight of the tier in kilograms, or <see langword="null"/>.</param>
/// <param name="Amount">The surcharge, in the currency of the list.</param>
public sealed record GeoWeightTier(decimal? UpToKg, decimal Amount);
