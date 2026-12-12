// <copyright file="LandedCostPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// The allocation of a landed cost computed without storing anything.
/// </summary>
/// <param name="Allocations">The shares.</param>
/// <param name="Totals">The totals.</param>
public sealed record LandedCostPreviewDto(IReadOnlyList<LandedCostAllocationDto> Allocations, LandedCostTotalsDto Totals);
