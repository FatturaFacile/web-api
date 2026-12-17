// <copyright file="CostTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>The totals of a cost report.</summary>
/// <param name="StandardForTarget">The standard of the planned quantity.</param>
/// <param name="StandardForOutput">The standard of the received quantity.</param>
/// <param name="Actual">The actual cost.</param>
/// <param name="ReceivedValue">The value received.</param>
/// <param name="WipBalance">The work in progress balance.</param>
/// <param name="Variance">The variance.</param>
public sealed record CostTotalsDto(decimal StandardForTarget, decimal StandardForOutput, decimal Actual, decimal ReceivedValue, decimal WipBalance, decimal Variance);
