// <copyright file="ListForecastsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Lists the forecasts by date.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="MfgItemId">The item filter.</param>
public sealed record ListForecastsQuery(GridRequest Grid, string? MfgItemId) : IQuery<GridResult<DemandForecastDto>>;
