// <copyright file="ForecastLowestBalanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// The day the cash of a projection is the lowest.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="Balance">The cash at the end of the day.</param>
public sealed record ForecastLowestBalanceDto(DateOnly Date, decimal Balance);
