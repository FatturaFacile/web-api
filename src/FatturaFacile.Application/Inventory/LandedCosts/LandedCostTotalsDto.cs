// <copyright file="LandedCostTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// The totals of an allocation preview.
/// </summary>
/// <param name="Allocated">The sum of the shares.</param>
/// <param name="Difference">What the shares leave of the amount (zero: the split is exact).</param>
public sealed record LandedCostTotalsDto(decimal Allocated, decimal Difference);
