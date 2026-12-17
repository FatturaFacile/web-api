// <copyright file="RoutingLeadTimeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Routings.Calculation;

/// <summary>The lead time of the lot.</summary>
/// <param name="TotalMinutes">The minutes with overlap.</param>
/// <param name="SerialMinutes">The minutes without overlap.</param>
/// <param name="OverlapSavingMinutes">The minutes saved.</param>
/// <param name="Calendar">The placement, when a start was given.</param>
public sealed record RoutingLeadTimeDto(decimal TotalMinutes, decimal SerialMinutes, decimal OverlapSavingMinutes, RoutingCalendarDto? Calendar);
