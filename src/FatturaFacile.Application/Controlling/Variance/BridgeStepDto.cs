// <copyright file="BridgeStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Variance;

/// <summary>One step of the margin bridge.</summary>
/// <param name="Key">The key.</param>
/// <param name="Label">The label.</param>
/// <param name="Value">The amount.</param>
/// <param name="Type">"total" for the two ends, "delta" for the effects.</param>
/// <param name="Favorable">Whether an effect is not negative; null on the ends.</param>
public sealed record BridgeStepDto(string Key, string Label, decimal Value, string Type, bool? Favorable = null);
