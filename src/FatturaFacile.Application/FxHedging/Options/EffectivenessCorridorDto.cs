// <copyright file="EffectivenessCorridorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Options;

/// <summary>The dollar-offset corridor of the effectiveness test of a hedge.</summary>
public sealed record EffectivenessCorridorDto
{
    /// <summary>Gets the lower bound in percent.</summary>
    public decimal Low { get; init; }

    /// <summary>Gets the upper bound in percent.</summary>
    public decimal High { get; init; }
}
