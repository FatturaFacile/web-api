// <copyright file="CockpitWipDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>The work in progress of the released and running orders.</summary>
/// <param name="Valuation">The posted value.</param>
/// <param name="StandardCost">The standard cost.</param>
/// <param name="Variance">The difference.</param>
public sealed record CockpitWipDto(decimal Valuation, decimal StandardCost, decimal Variance);
