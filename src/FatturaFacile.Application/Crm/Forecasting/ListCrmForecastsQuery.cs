// <copyright file="ListCrmForecastsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>Lists the saved forecasts.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Period">Only this period.</param>
public sealed record ListCrmForecastsQuery(GridRequest Grid, string? Period) : IQuery<GridResult<CrmForecastDto>>;
