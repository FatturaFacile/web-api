// <copyright file="ForecastDayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// One day of a liquidity projection.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="Inflows">The money coming in that day.</param>
/// <param name="Outflows">The money going out that day.</param>
/// <param name="Balance">The cash at the end of the day.</param>
public sealed record ForecastDayDto(DateOnly Date, decimal Inflows, decimal Outflows, decimal Balance);
