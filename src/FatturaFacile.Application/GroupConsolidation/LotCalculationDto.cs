// <copyright file="LotCalculationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A preview of the unrealized profit; nothing is stored.</summary>
/// <param name="Items">The lots.</param>
/// <param name="Totals">The group totals.</param>
public sealed record LotCalculationDto(IReadOnlyList<CalculatedLotDto> Items, LotTotalsDto Totals);
