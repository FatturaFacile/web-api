// <copyright file="RoutingCostCenterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Routings.Calculation;

/// <summary>The cost of a cost center.</summary>
/// <param name="CostCenterId">The cost center, null when unassigned.</param>
/// <param name="Total">The cost.</param>
public sealed record RoutingCostCenterDto(Guid? CostCenterId, decimal Total);
