// <copyright file="WipGenerationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Wip;

/// <summary>A generated valuation.</summary>
/// <param name="Lines">The lines.</param>
/// <param name="TotalValuation">The total value.</param>
public sealed record WipGenerationDto(IReadOnlyList<WipValuationDto> Lines, decimal TotalValuation);
