// <copyright file="LiquidityForecastDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// The liquidity forecast of one currency: the cash today and the projection of each scenario. Nothing is stored.
/// </summary>
/// <param name="AsOf">The first day of the forecast.</param>
/// <param name="Until">The last day of the forecast.</param>
/// <param name="Currency">The currency.</param>
/// <param name="OpeningCash">The cash of the active bank accounts and cash registers in the currency.</param>
/// <param name="MinimumBalance">The minimum balance that was asked for, if any.</param>
/// <param name="Scenarios">The projection of each scenario.</param>
public sealed record LiquidityForecastDto(
    DateOnly AsOf,
    DateOnly Until,
    string Currency,
    decimal OpeningCash,
    decimal? MinimumBalance,
    IReadOnlyList<ForecastProjectionDto> Scenarios);
