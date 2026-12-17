// <copyright file="CostElementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>One cost element of an order.</summary>
/// <param name="StandardUnitCost">The frozen standard unit cost.</param>
/// <param name="StandardForTarget">The standard of the planned quantity.</param>
/// <param name="StandardForOutput">The standard of the received quantity.</param>
/// <param name="Actual">The actual cost.</param>
/// <param name="Variance">The variance.</param>
public sealed record CostElementDto(decimal StandardUnitCost, decimal StandardForTarget, decimal StandardForOutput, decimal Actual, decimal Variance);
