// <copyright file="MarginDeltaDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>The change of a figure against the baseline.</summary>
/// <param name="Delta">The difference.</param>
/// <param name="DeltaPercent">The difference over the absolute baseline.</param>
public sealed record MarginDeltaDto(decimal Delta, decimal DeltaPercent);
