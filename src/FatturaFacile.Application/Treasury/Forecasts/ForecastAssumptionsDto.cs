// <copyright file="ForecastAssumptionsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// The assumptions a scenario applies to the expected flows.
/// </summary>
/// <param name="CollectionDelayDays">The days the collections are delayed by.</param>
/// <param name="DisbursementAccelerationDays">The days the payments are brought forward by.</param>
/// <param name="SalesGrowthFactor">The factor the expected inflows are multiplied by.</param>
public sealed record ForecastAssumptionsDto(int CollectionDelayDays, int DisbursementAccelerationDays, decimal SalesGrowthFactor);
