// <copyright file="ListSafeHarbourRatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.SafeHarbour;

/// <summary>Lists the safe harbour rates, the latest year first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filters">The filters.</param>
public sealed record ListSafeHarbourRatesQuery(GridRequest Grid, SafeHarbourRateFilters Filters) : IQuery<GridResult<SafeHarbourRateDto>>;
