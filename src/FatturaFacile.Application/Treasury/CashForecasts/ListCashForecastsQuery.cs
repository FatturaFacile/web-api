// <copyright file="ListCashForecastsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.CashForecasts;

/// <summary>
/// Lists the stored cash forecasts of the tenant, the latest calculation date first.
/// </summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListCashForecastsQuery(GridRequest Grid) : IQuery<GridResult<CashForecastDto>>;
