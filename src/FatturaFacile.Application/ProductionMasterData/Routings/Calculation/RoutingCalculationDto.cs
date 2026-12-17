// <copyright file="RoutingCalculationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Routings.Calculation;

/// <summary>The lead time and standard cost of a routing for a lot.</summary>
/// <param name="RoutingId">The routing.</param>
/// <param name="Quantity">The lot.</param>
/// <param name="IncludeOverlap">Whether overlap was applied.</param>
/// <param name="LeadTime">The lead time.</param>
/// <param name="Steps">The steps.</param>
/// <param name="Cost">The cost.</param>
public sealed record RoutingCalculationDto(
    Guid RoutingId,
    decimal Quantity,
    bool IncludeOverlap,
    RoutingLeadTimeDto LeadTime,
    IReadOnlyList<RoutingStepDto> Steps,
    RoutingCostSummaryDto Cost);
