// <copyright file="RpThresholdsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The load percentages the colour bands start at.</summary>
/// <param name="Yellow">The load from which the band is yellow.</param>
/// <param name="Red">The load above which the band is red.</param>
public sealed record RpThresholdsDto(decimal Yellow, decimal Red);
