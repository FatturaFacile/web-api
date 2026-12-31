// <copyright file="GeoWeightTierInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>A weight tier as sent by a request.</summary>
/// <param name="UpToKg">The largest weight of the tier.</param>
/// <param name="Amount">The surcharge.</param>
public sealed record GeoWeightTierInput(decimal? UpToKg, decimal? Amount);
