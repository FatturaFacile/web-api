// <copyright file="Projection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>A rolling cash projection with the figures the indicators read.</summary>
/// <param name="Days">The figures of every day of the horizon, the first day included.</param>
/// <param name="Dto">The projection as the API writes it.</param>
/// <param name="Horizons">The summaries of the 30, 60, 90 and 180 day horizons.</param>
public sealed record Projection(IReadOnlyList<DayFigures> Days, ProjectionDto Dto, IReadOnlyList<HorizonSummaryDto> Horizons);
