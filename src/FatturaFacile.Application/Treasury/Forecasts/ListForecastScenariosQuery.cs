// <copyright file="ListForecastScenariosQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// Lists the forecast scenarios of the tenant, by code.
/// </summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListForecastScenariosQuery(GridRequest Grid) : IQuery<GridResult<ForecastScenarioDto>>;
