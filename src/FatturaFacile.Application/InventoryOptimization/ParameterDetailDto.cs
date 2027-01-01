// <copyright file="ParameterDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The parameter detail dto.</summary>
/// <param name="Calculation">The calculation.</param>
/// <param name="Seasonality">The seasonality.</param>
/// <param name="LeadTime">The lead time.</param>
public sealed record ParameterDetailDto(ParameterDto Calculation, IReadOnlyList<SeasonalIndexDto> Seasonality, LeadTimeDto LeadTime);
