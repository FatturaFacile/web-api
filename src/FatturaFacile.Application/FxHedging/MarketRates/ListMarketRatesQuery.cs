// <copyright file="ListMarketRatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.MarketRates;

/// <summary>Lists the market rates of the company and the baseline, the newest day first.</summary>
/// <param name="Grid">The paging and sorting of the grid.</param>
/// <param name="Filters">The filters.</param>
public sealed record ListMarketRatesQuery(GridRequest Grid, MarketRateFilters Filters) : IQuery<GridResult<MarketRateDto>>;
