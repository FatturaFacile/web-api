// <copyright file="GetCashForecastQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.CashForecasts;

/// <summary>
/// Shows one stored cash forecast with its lines.
/// </summary>
/// <param name="ForecastId">The forecast.</param>
public sealed record GetCashForecastQuery(Guid ForecastId) : IQuery<CashForecastDetailDto>;
