// <copyright file="AbcComputedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>A computed batch.</summary>
/// <param name="Calculation">The calculation.</param>
/// <param name="Detail">The comparison with the volume based costing.</param>
public sealed record AbcComputedDto(AbcCalculationDto Calculation, AbcDetailDto Detail);
